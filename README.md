# DocuPulse AI

> **AI-Powered Enterprise Document & Knowledge Hub (RAG SaaS)** — Built natively on **ASP.NET Core 10**, **EF Core 10**, **SQL Server 2025 Native Vectors**, **Microsoft.Extensions.AI**, and **React 19 + TypeScript**.

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![SQL Server 2025](https://img.shields.io/badge/SQL%20Server-2025%20Native%20Vector-CC2927?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![React 19](https://img.shields.io/badge/React-19-61DAFB?logo=react&logoColor=000)](https://react.dev/)
[![Sprint Status](https://img.shields.io/badge/Sprint-Day%201%20Morning%20Complete-10B981)](#7-day-implementation-tracker)

---

## Quick Navigation

- [Architecture Overview](#architecture-overview)
- [7-Day Implementation Tracker](#7-day-implementation-tracker)
- [Interactive Quickstart](#interactive-quickstart)
- [Multi-Tenant Security & Vector Schema](#multi-tenant-security--vector-schema)
- [Architecture Decision Records (ADRs)](#architecture-decision-records-adrs)
- [Learning Reports (PDF)](#learning-reports-pdf)

---

## Architecture Overview

DocuPulse AI separates heavy PDF ingestion (**Pipeline A**) from latency-sensitive cited RAG streaming (**Pipeline B**), backed by a single **SQL Server 2025** database so relational permissions, full-text keywords, and dense vectors remain transactionally consistent.

```mermaid
flowchart LR
    subgraph Client["Frontend (React 19 + Vite)"]
        UI["3-Pane Split Workspace"]
        SSE["fetch() SSE Client + AbortController"]
        PDF["react-pdf + Normalized Highlight Overlay"]
    end

    subgraph API["Backend (ASP.NET Core 10 Minimal APIs)"]
        Auth["JWT + Tenant Claims + RBAC"]
        Queue["Bounded Channel&lt;IngestionJob&gt; + BackgroundService"]
        RAG["Hybrid RRF Retriever + Grounding Guardrail"]
    end

    subgraph Data["Data & AI Services"]
        SQL["SQL Server 2025 (SqlVector + Global Query Filters)"]
        Store["IFileStorageService (Local / Blob)"]
        AI["Microsoft.Extensions.AI (OpenAI / Ollama)"]
    end

    UI --> Auth
    UI --> Queue --> SQL
    Queue --> Store
    Queue --> AI
    SSE --> RAG --> SQL
    RAG --> AI
    RAG --> PDF
```

---

## 7-Day Implementation Tracker

### Day 1 — Foundation, SQL Server 2025 & Multi-Tenant Auth
- **Morning Block (Completed)**
  - [x] Initialize `DocuPulse.slnx` and `src/DocuPulse.Api` targeting `.NET 10`
  - [x] Configure `docker-compose.yml` with `mcr.microsoft.com/mssql/server:2025-latest`
  - [x] Install EF Core `10.0.16`, JWT Bearer, OpenAPI, Scalar, FluentValidation, and OpenTelemetry packages
  - [x] Implement `ITenantEntity`, `ICurrentTenantService`, and all 6 domain entities (`Tenants`, `Users`, `Documents`, `DocumentChunks`, `ChatSessions`, `ChatMessages`)
  - [x] Configure `AppDbContext` with Global Query Filters, `SaveChangesAsync` tenant stamping/guard, `TenantId`-leading indexes, and `SqlVector<float>` (`vector(1536)`)
  - [x] Generate & apply `InitialCreate` EF Core migration to SQL Server 2025
- **Afternoon Block (Up Next)**
  - [ ] Implement `JwtTokenService` & `RbacPolicies` (`RequireAdmin`, `RequireEditorOrAdmin`)
  - [ ] Build Auth Vertical Slice (`POST /api/auth/register`, `/login`, `/demo?role=admin|viewer`)
  - [ ] Add RFC 7807 `GlobalExceptionHandler` & `DatabaseSeeder`

### Upcoming Days
- [ ] **Day 2:** `IFileStorageService`, Upload API (`202 Accepted`, `%PDF-`, SHA-256 dedup), `Channel<IngestionJob>`, `PdfPigExtractor`, `SlidingWindowChunker`
- [ ] **Day 3:** `Microsoft.Extensions.AI` embeddings (`ContentHash` cache), vector persistence, `/api/documents/events` SSE, Demo PDF seeding
- [ ] **Day 4:** `HybridRetriever` (`VectorDistance` + lexical + RRF), grounding guardrail, `/api/chat/sessions/{id}/stream` SSE, rate limiting
- [ ] **Day 5:** React 19 + Vite scaffold, `openapi-typescript` client, Login/Demo UX, 3-pane layout, live upload queue
- [ ] **Day 6:** `streamSsePost`, `[1]` clickable citation pills, `react-pdf` + zoom-safe normalized highlight overlays
- [ ] **Day 7:** xUnit + Testcontainers SQL Server 2025 tests, Vitest + Playwright E2E, GitHub Actions CI, cloud deploy & demo GIF

---

## Interactive Quickstart

<details>
<summary><strong>1. Start SQL Server 2025 & Verify Container Health</strong></summary>

```powershell
docker compose up -d
docker ps --filter "name=docupulse-sql2025"
```

> **Note:** `docupulse-sql2025` maps host port **`1435`** -> container `1433` to avoid colliding with any local Windows SQL Server instance on `1433`.

</details>

<details>
<summary><strong>2. Configure Local Secrets & Apply Database Migrations</strong></summary>

```powershell
dotnet user-secrets init --project src/DocuPulse.Api
dotnet user-secrets set "Jwt:SigningKey" "YOUR_MIN_32_BYTE_DEVELOPMENT_SIGNING_KEY_HERE" --project src/DocuPulse.Api
dotnet ef database update --project src/DocuPulse.Api
```

</details>

<details>
<summary><strong>3. Run API & Explore Interactive OpenAPI (Scalar)</strong></summary>

```powershell
dotnet run --project src/DocuPulse.Api
```

Once running in `Development`, visit:
- Health Check: `https://localhost:<port>/health`
- Interactive API Docs (Scalar): `https://localhost:<port>/scalar/v1`

</details>

---

## Multi-Tenant Security & Vector Schema

<details>
<summary><strong>How Tenant Isolation Works in AppDbContext</strong></summary>

1. Every tenant-scoped entity implements [`ITenantEntity`](file:///d:/Nimasha/Private/My%20Project/New%20folder/src/DocuPulse.Api/Common/Persistence/ITenantEntity.cs).
2. [`AppDbContext`](file:///d:/Nimasha/Private/My%20Project/New%20folder/src/DocuPulse.Api/Common/Persistence/AppDbContext.cs) applies **EF Core Global Query Filters** (`e.TenantId == ActiveTenantId`) across `Users`, `Documents`, `DocumentChunks`, `ChatSessions`, and `ChatMessages`.
3. When unauthenticated (`TenantId == null`), `ActiveTenantId` resolves to `Guid.Empty`, failing closed (`0` rows returned) unless `.IgnoreQueryFilters()` is explicitly called by auth/seeding flows.
4. `SaveChanges` / `SaveChangesAsync` auto-stamps `TenantId` on newly added entities and throws `UnauthorizedAccessException` if any cross-tenant insert, update, or delete is attempted.

</details>

<details>
<summary><strong>Switching Vector Dimensions (OpenAI 1536 vs Ollama 384)</strong></summary>

SQL Server 2025 fixes `vector(N)` width at migration time. This project defaults to **`vector(1536)`** for OpenAI `text-embedding-3-small`.

To switch to local Ollama (`all-minilm` = `384`) before seeding production data:
1. Update `AiProvider:Mode` to `"Ollama"` and `AiProvider:EmbeddingDimensions` to `384` in [`appsettings.json`](file:///d:/Nimasha/Private/My%20Project/New%20folder/src/DocuPulse.Api/appsettings.json).
2. Recreate the migration (`dotnet ef migrations remove` -> `dotnet ef migrations add InitialCreate`) and run `dotnet ef database update`.

</details>

---

## Architecture Decision Records (ADRs)

<details>
<summary><strong>ADR-01: SQL Server 2025 Native Vectors vs. External Vector DB (Pinecone / Qdrant)</strong></summary>

Storing `SqlVector<float>` in `DocumentChunks` alongside `TenantId`, relational metadata, and full-text content eliminates cross-service sync bugs, guarantees atomic cascade deletes, and enforces tenant isolation in a single ACID query.

</details>

<details>
<summary><strong>ADR-02: Native ASP.NET Core SSE vs. SignalR</strong></summary>

LLM token streaming and ingestion progress updates are unidirectional server-to-client streams. Standard HTTP `text/event-stream` (`TypedResults.ServerSentEvents` + `fetch()` `ReadableStream`) avoids SignalR hub state and cleanly honors `HttpContext.RequestAborted` cancellation.

</details>

<details>
<summary><strong>ADR-03: Normalized Top-Left Bounding Boxes ([0..1])</strong></summary>

Converting PdfPig's bottom-left PDF point coordinates into top-left `[0..1]` page ratios at ingestion time allows React highlights to render via CSS percentages (`left`, `top`, `width`, `height`), keeping overlays pixel-aligned across `75%`–`150%` zoom levels.

</details>

---

## Learning Reports (PDF)

| Milestone | Report | Key Topics Covered |
| :--- | :--- | :--- |
| **Day 1 — Morning** | [Day1_Morning_Implementation_Report.pdf](file:///d:/Nimasha/Private/My%20Project/New%20folder/reports/Day1_Morning_Implementation_Report.pdf) | .NET 10 scaffolding, Docker SQL Server 2025, `SqlVector<float>`, Global Query Filters, `SaveChangesAsync` guard, `InitialCreate` migration |
