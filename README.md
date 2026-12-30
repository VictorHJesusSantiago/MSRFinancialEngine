<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-Current-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-README__PT.md-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-README__ES.md-C60B1E?style=for-the-badge)](README_ES.md)

</div>

---

<div align="center">

```
███╗   ███╗███████╗██████╗
████╗ ████║██╔════╝██╔══██╗
██╔████╔██║███████╗██████╔╝
██║╚██╔╝██║╚════██║██╔══██╗
██║ ╚═╝ ██║███████║██║  ██║
╚═╝     ╚═╝╚══════╝╚═╝  ╚═╝
      Multi-Source Financial Reconciliation Engine
```

---

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16--alpine-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![EF Core](https://img.shields.io/badge/EF%20Core-8.0.10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![JWT](https://img.shields.io/badge/Auth-JWT%20Bearer-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)](https://jwt.io/)
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)
[![xUnit](https://img.shields.io/badge/Tests-xUnit%202.5.3-5C2D91?style=for-the-badge)](https://xunit.net/)
[![Swagger](https://img.shields.io/badge/API%20Docs-Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://swagger.io/)

<br/>

> **A multi-tenant financial reconciliation engine that ingests bank statements, ERP exports and invoices from**
> **heterogeneous sources, matches transactions automatically, and routes what does not match to human review.**

<br/>

![Controllers](https://img.shields.io/badge/Controllers-12-512BD4?style=flat-square)
![Import Formats](https://img.shields.io/badge/Import%20Formats-5-2496ED?style=flat-square)
![Test Files](https://img.shields.io/badge/Test%20Files-38-5C2D91?style=flat-square)
![Migrations](https://img.shields.io/badge/EF%20Migrations-8-336791?style=flat-square)
![Projects](https://img.shields.io/badge/Solution%20Projects-5-512BD4?style=flat-square)

</div>

---

## 📑 Table of Contents

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ System**
- [Overview](#-overview)
- [System Architecture](#-system-architecture)
- [Technology Stack](#-technology-stack)
- [Design Patterns](#-design-patterns-applied)
- [Project Structure](#-project-structure)

**📦 Modules**
- [Domain](#-domain--entities--enums)
- [Application — Import](#-import--source-ingestion)
- [Application — Matching](#-matching-engine)
- [Application — Workflow](#-workflow--approval-decisions)
- [Application — Audit & Reports](#-audit--reports)
- [Application — Currency & Retention](#-currency--retention)
- [Infrastructure](#-infrastructure--persistence--auth)
- [Api](#-api--controllers--middleware)

</td>
<td valign="top" width="50%">

**💼 Business**
- [Business Rules](#-business-rules)
- [Functional Requirements](#-functional-requirements)
- [Non-Functional Requirements](#-non-functional-requirements)

**📐 Design**
- [Data Model](#-data-model)
- [System Flows](#-system-flows)
- [Async Import Flow](#async-import-flow)
- [Matching Flow](#matching-run-flow)
- [Refresh Token Rotation](#refresh-token-rotation-flow)

**🔐 Security & Ops**
- [Security](#-security)
- [Installation & Execution](#-installation--execution)
- [Automated Tests](#-automated-tests)
- [Metrics & Monitoring](#-metrics--monitoring)
- [Known Limitations](#-known-limitations)

</td>
</tr>
</table>

---

</details>

## 🌟 Overview

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

**MSR Financial Engine** is a .NET 8 / ASP.NET Core Web API that ingests bank statements, ERP exports, and electronic invoices from heterogeneous sources, normalizes everything into a single canonical transaction model, and reconciles it automatically through a combination of **deterministic rules** and **fuzzy matching**. Whatever the engine cannot confidently match becomes a `Divergence` routed to a human reviewer, with a full audit trail behind every automated and manual decision.

The system is built **multi-tenant and multi-currency from the first migration**: every transactional entity carries a `CompanyId`, isolation is enforced centrally through EF Core global query filters rather than by convention in each query, and currency conversion always uses the historical exchange rate recorded for the transaction date, never the current rate, so a reconciliation stays auditable months later.

The solution follows a strict **layered dependency direction** — `Api → Infrastructure → Application → Domain` — with `Domain` depending on nothing and `Application` depending only on abstractions (`IRepository<T>`), never on EF Core directly. This keeps the matching and normalization core testable and free of infrastructure concerns.

### 🎯 System Objectives

| Objective | Description |
|-----------|-------------|
| 📥 **Multi-format ingestion** | Parse CSV, OFX, MT940, ERP JSON and NF-e XML into one canonical shape via `ISourceImporter` |
| Idempotent imports | SHA-256 fingerprints skip matching rows on sequential reimports; concurrent insert races remain tracked as M5. |
| 🎯 **Deterministic matching** | Exact-key comparison (reference document, or amount + date within tolerance) runs first and cheaply |
| 🧮 **Fuzzy matching** | Weighted score combining description similarity (60%), amount proximity (25%) and date proximity (15%) |
| ⚖️ **Divergence workflow** | Unmatched transactions become `Divergence` records with a typed reason, assignable and auditable |
| 🏢 **Multi-company isolation** | `CompanyId` filtering enforced at the data-access layer via EF Core global query filters |
| 💱 **Multi-currency, auditable FX** | Conversion uses the exchange rate stored for the transaction's own date, never today's rate |
| 🔐 **JWT auth with rotation** | Access + refresh tokens, refresh rotation, and full-session revocation on reuse of a revoked token |
| Auditable event history | Relevant actions write an AuditEvent; archived copies are hash-verifiable. |
| Async, crash-safe imports | Uploads submitted through the asynchronous route are queued as ImportJob rows claimed with FOR UPDATE SKIP LOCKED, safe across restarts. |

---

</details>

## 🏗️ System Architecture

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Module Diagram

```mermaid
flowchart TB
    subgraph API["🌐  API LAYER — MSRFinancialEngine.Api"]
        direction LR
        CTRL["Controllers\n─────────────\nAuth · Transactions · Import\nMatchingRules · Divergences\nReports · Users · Companies"]
        MW["Middleware\n─────────────\nRequestContext\nExceptionHandling\nCompanyContext"]
    end

    subgraph APP["⚙️  APPLICATION LAYER — MSRFinancialEngine.Application"]
        direction TB
        IMPORT["📥 Import\nISourceImporter\nCsv · Ofx · Mt940\nErpJson · NfeXml"]
        MATCH["🎯 Matching\nMatchingEngine\nDeterministic + Fuzzy\nStrategies"]
        WF["✅ Workflow\nApprovalWorkflowService\nRole-based decisions"]
        AUDIT["📝 Audit & Reports\nAuditService\nReportService"]
        CUR["💱 Currency\nCurrencyConversionService"]
    end

    subgraph DOM["🧬  DOMAIN LAYER — MSRFinancialEngine.Domain"]
        ENT["Entities & Enums\n─────────────────\nCanonicalTransaction\nMatchCandidate · Divergence\nApplicationUser · Company"]
    end

    subgraph INFRA["🗄️  INFRASTRUCTURE LAYER — MSRFinancialEngine.Infrastructure"]
        direction LR
        EF["EfRepository\nFinancialEngineDbContext\nGlobal query filters"]
        WORK["Background Workers\nImportJobWorker\nRetentionWorker"]
        AUTHI["Auth\nJwtTokenIssuer\nDatabaseSeeder"]
    end

    subgraph EXT["🐘  EXTERNAL"]
        PG[("PostgreSQL 16\nadvisory locks\nFOR UPDATE SKIP LOCKED")]
        FS[("File System\nAudit archive JSONL\nImport staging")]
    end

    CTRL --> MW --> IMPORT & MATCH & WF & AUDIT & CUR
    IMPORT --> ENT
    MATCH --> ENT
    WF --> ENT
    AUDIT --> ENT
    IMPORT -.->|IRepository<T>| EF
    MATCH -.->|IRepository<T>| EF
    WF -.->|IRepository<T>| EF
    AUDIT -.->|IRepository<T>| EF
    EF --> PG
    WORK --> EF
    AUTHI --> PG
    AUDIT --> FS

    style API fill:#1e3a5f,color:#fff,stroke:#4a90d9
    style APP fill:#1a3a1a,color:#fff,stroke:#4caf50
    style DOM fill:#3a1a1a,color:#fff,stroke:#e57373
    style INFRA fill:#3a2a1a,color:#fff,stroke:#ffb74d
    style EXT fill:#2a1a3a,color:#fff,stroke:#ce93d8
```

### Architecture Layers

```mermaid
flowchart LR
    subgraph L1["🌐 Api"]
        A1["Controllers\nMiddleware"]
    end
    subgraph L2["🗄️ Infrastructure"]
        B1["EF Core\nWorkers · Auth"]
    end
    subgraph L3["⚙️ Application"]
        C1["Import · Matching\nWorkflow · Audit"]
    end
    subgraph L4["🧬 Domain"]
        D1["Entities · Enums\nNo dependencies"]
    end

    L1 --> L2 --> L3 --> L4

    style L1 fill:#1565C0,color:#fff
    style L2 fill:#2E7D32,color:#fff
    style L3 fill:#6A1B9A,color:#fff
    style L4 fill:#BF360C,color:#fff
```

---

</details>

## 🛠️ Technology Stack

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

<table>
<thead>
<tr>
<th>Layer</th>
<th>Technology</th>
<th>Version</th>
<th>Purpose</th>
</tr>
</thead>
<tbody>
<tr>
<td rowspan="2"><strong>🧠 Language / Runtime</strong></td>
<td>C# / .NET</td>
<td>net8.0</td>
<td>Target framework across all five projects</td>
</tr>
<tr>
<td>Nullable + ImplicitUsings</td>
<td>enabled</td>
<td>Enabled solution-wide in every <code>.csproj</code></td>
</tr>
<tr>
<td rowspan="2"><strong>🌐 Web</strong></td>
<td>ASP.NET Core Web API</td>
<td>net8.0</td>
<td>Controller-based REST API, hosted in <code>MSRFinancialEngine.Api</code></td>
</tr>
<tr>
<td>Swashbuckle.AspNetCore</td>
<td>6.7.3</td>
<td>OpenAPI/Swagger UI with bearer-token security scheme</td>
</tr>
<tr>
<td rowspan="4"><strong>🗄️ Persistence</strong></td>
<td>PostgreSQL</td>
<td>16-alpine (Docker)</td>
<td>Primary relational store</td>
</tr>
<tr>
<td>Npgsql.EntityFrameworkCore.PostgreSQL</td>
<td>8.0.10</td>
<td>EF Core provider for PostgreSQL</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore</td>
<td>8.0.10</td>
<td>ORM, migrations, global query filters</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore.Design</td>
<td>8.0.10</td>
<td>Migration tooling (<code>dotnet ef</code>)</td>
</tr>
<tr>
<td rowspan="2"><strong>🔐 Auth</strong></td>
<td>Microsoft.AspNetCore.Authentication.JwtBearer</td>
<td>8.0.10</td>
<td>Bearer-token authentication middleware</td>
</tr>
<tr>
<td>System.IdentityModel.Tokens.Jwt</td>
<td>8.1.2</td>
<td>Token issuance (<code>JwtTokenIssuer</code>) and validation</td>
</tr>
<tr>
<td rowspan="2"><strong>🚦 Resilience</strong></td>
<td>System.Threading.RateLimiting</td>
<td>net8.0 built-in</td>
<td>Fixed-window rate limiter on the login endpoint</td>
</tr>
<tr>
<td>Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore</td>
<td>8.0.10</td>
<td><code>/health</code> endpoint, checks DB connectivity</td>
</tr>
<tr>
<td rowspan="2"><strong>📊 Observability</strong></td>
<td>System.Diagnostics.Metrics (<code>Meter</code>)</td>
<td>net8.0 built-in</td>
<td><code>EngineMetrics</code> — provider-agnostic counters, no OTel exporter dependency</td>
</tr>
<tr>
<td>X-Correlation-Id</td>
<td>custom</td>
<td>End-to-end request tracing via <code>RequestContextMiddleware</code></td>
</tr>
<tr>
<td rowspan="3"><strong>🧪 Testing</strong></td>
<td>xunit</td>
<td>2.5.3</td>
<td>Unit and integration test framework</td>
</tr>
<tr>
<td>Microsoft.AspNetCore.Mvc.Testing</td>
<td>8.0.10</td>
<td>In-memory <code>WebApplicationFactory</code> for API tests</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore.InMemory</td>
<td>8.0.10</td>
<td>In-memory provider for fast unit tests</td>
</tr>
<tr>
<td rowspan="2"><strong>📦 Deployment</strong></td>
<td>Docker / Dockerfile</td>
<td>—</td>
<td><code>src/MSRFinancialEngine.Api/Dockerfile</code>, multi-stage build</td>
</tr>
<tr>
<td>docker-compose</td>
<td>—</td>
<td><code>docker-compose.yml</code> — Postgres 16 + API, one command bring-up</td>
</tr>
</tbody>
</table>

---

</details>

## 🎨 Design Patterns Applied

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Pattern | Where | Rationale |
|---------|-------|-----------|
| 🧩 **Strategy** | `ISourceImporter` (`CsvBankStatementImporter`, `OfxBankStatementImporter`, `Mt940BankStatementImporter`, `ErpJsonImporter`, `NfeXmlImporter`) | New import formats plug in without touching the normalization or matching core |
| 🧩 **Strategy** | `IMatchingStrategy` (`DeterministicMatchingStrategy`, `FuzzyMatchingStrategy`) | Matching algorithms are interchangeable and independently testable |
| 🏭 **Factory** | `SourceImporterFactory` | Resolves the correct `ISourceImporter` from a `SourceType` enum value |
| 📚 **Repository** | `IRepository<T>` / `EfRepository<T>` | Application layer never references `DbContext` directly, keeping it EF-agnostic |
| 🧱 **Layered / Clean Architecture** | Solution structure `Api → Infrastructure → Application → Domain` | Dependencies point inward only; `Domain` has zero references |
| 🚦 **Middleware pipeline** | `RequestContextMiddleware`, `ExceptionHandlingMiddleware`, `CompanyContextMiddleware` | Cross-cutting concerns (correlation id, error shape, tenant scoping) composed declaratively |
| 🔎 **Global Query Filter (multi-tenancy)** | `FinancialEngineDbContext` + `EntityConfigurations` | Company isolation enforced once, centrally, instead of per-query discipline |
| 🗃️ **Unit of Work (implicit)** | `FinancialEngineDbContext.SaveChangesAsync` per request scope | Each HTTP request commits a single consistent transaction |
| Idempotent Consumer | SHA-256 transaction fingerprint checked before insert | Sequential reimports skip known rows; concurrent duplicate inserts remain the documented M5 race. |
| 🏗️ **Background Worker (Competing Consumers)** | `ImportJobWorker`, `RetentionWorker` with `FOR UPDATE SKIP LOCKED` | Multiple API instances can process the same job queue without double-processing |
| 🛡️ **Guard Clause** | Role/company checks throughout `ApprovalWorkflowService`, controllers | Authorization failures return explicit 403s instead of silently degrading |

---

</details>

## 📁 Project Structure

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

```
MSRFinancialEngine/
│
├── 📄 MSRFinancialEngine.slnx           # Solution file (5 projects)
├── 📄 NuGet.Config                      # Package source configuration
├── 📄 docker-compose.yml                # Postgres 16 + API, one-command bring-up
├── 📄 .gitignore
├── 📂 .github/workflows/
│   └── 📄 ci.yml                        # CI pipeline
│
├── 📂 docs/
│   └── 📄 architecture.md               # Original design notes (PT-BR), module map, data model, roadmap
│
├── 📂 src/
│   ├── 📂 MSRFinancialEngine.Domain/           # Entities and enums, zero dependencies
│   │   ├── 📂 Entities/                        # 14 entity classes (Company, CanonicalTransaction, ...)
│   │   ├── 📄 Enums.cs                         # SourceType, MatchingRuleType, UserRole, ...
│   │   └── 📄 MSRFinancialEngine.Domain.csproj
│   │
│   ├── 📂 MSRFinancialEngine.Application/      # Use cases, no EF Core reference
│   │   ├── 📂 Abstractions/                    # ICompanyContext, IRepository, PagedResult
│   │   ├── 📂 Audit/                           # AuditService, AuditArchiveService
│   │   ├── 📂 Auth/                            # AuthService, IPasswordHasher, Pbkdf2PasswordHasher
│   │   ├── 📂 Currency/                        # CurrencyConversionService
│   │   ├── 📂 Import/                          # 5 ISourceImporter implementations + ImportService/ImportJobService
│   │   ├── 📂 Matching/                        # MatchingEngine, 2 IMatchingStrategy implementations
│   │   ├── 📂 Observability/                   # EngineMetrics (System.Diagnostics.Metrics)
│   │   ├── 📂 Reports/                         # ReportService, ReportModels
│   │   ├── 📂 Retention/                       # RetentionService
│   │   └── 📂 Workflow/                        # ApprovalWorkflowService
│   │
│   ├── 📂 MSRFinancialEngine.Infrastructure/   # EF Core, workers, JWT, DI wiring
│   │   ├── 📂 Audit/                           # FileSystemAuditArchiveStore
│   │   ├── 📂 Auth/                            # DatabaseSeeder, JwtTokenIssuer, JwtOptions
│   │   ├── 📂 Import/                          # ImportJobWorker, PostgresImportJobClaimer
│   │   ├── 📂 Persistence/                     # FinancialEngineDbContext, EfRepository, 8 migrations
│   │   ├── 📂 Retention/                       # RetentionWorker
│   │   └── 📄 DependencyInjection.cs           # AddFinancialEngineInfrastructure()
│   │
│   └── 📂 MSRFinancialEngine.Api/              # ASP.NET Core host
│       ├── 📂 Controllers/                     # 12 controllers (Auth, Transactions, Import, ...)
│       ├── 📂 Middleware/                      # RequestContext, ExceptionHandling, CompanyContext
│       ├── 📄 Program.cs                       # DI wiring, JWT setup, migration-on-startup, seeding
│       ├── 📄 Dockerfile                       # Multi-stage build
│       ├── 📄 appsettings.json / .Development.json
│       └── 📄 MSRFinancialEngine.Api.http      # Manual HTTP request collection
│
├── 📂 tests/
│   └── 📂 MSRFinancialEngine.Tests/            # 38 C# test source files (xUnit)
│       ├── 📂 Api/                             # Integration tests via ApiTestFactory
│       ├── 📂 Audit/, Currency/, Import/, Matching/, MultiCompany/, Reports/, Retention/, Workflow/
│
├── 📄 README.md                          # 🇺🇸 English (primary)
├── 📄 README_PT.md                       # 🇧🇷 Português
└── 📄 README_ES.md                       # 🇪🇸 Español
```

---

</details>

## 📦 System Modules

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### 🧬 Domain — Entities & Enums

The `MSRFinancialEngine.Domain` project has no project references. It defines the vocabulary every other layer speaks.

| Group | Members |
|-------|---------|
| Financial entities | `Company`, `Source`, `RawTransaction`, `CanonicalTransaction`, `ExchangeRate` |
| Matching entities | `MatchingRule`, `MatchCandidate`, `Divergence`, `ApprovalDecision` |
| Identity entities | `ApplicationUser`, `RefreshToken` |
| Operational entities | `ImportJob`, `AuditEvent`, `AuditArchive` |
| Enums | `SourceType`, `MatchingRuleType`, `MatchCandidateStatus`, `DivergenceReason`, `DivergenceStatus`, `ApprovalDecisionType`, `UserRole` |

---

### 📥 Import — Source Ingestion

`ISourceImporter` is implemented once per external format; `SourceImporterFactory` resolves the right one from a source's `SourceType`.

| Importer | `SourceType` | Format | Config example |
|----------|--------------|--------|-----------------|
| `CsvBankStatementImporter` | `BankStatementCsv` (0) | Bank statement CSV | `{"delimiter":",","dateFormat":"yyyy-MM-dd","hasHeader":true,"defaultCurrency":"BRL"}` |
| `OfxBankStatementImporter` | `BankStatementOfx` (1) | Bank statement OFX | `{"defaultCurrency":"BRL"}` |
| `ErpJsonImporter` | `ErpJson` (2) | ERP JSON export | `{}` |
| `NfeXmlImporter` | `InvoiceXmlNfe` (3) | Brazilian e-invoice XML (NF-e) | `{"defaultCurrency":"BRL"}` |
| `Mt940BankStatementImporter` | `BankStatementMt940` (4) | SWIFT MT940 bank statement | `{"defaultCurrency":"BRL"}` |

`ImportService` orchestrates synchronous imports; `ImportJobService` and `IImportJobClaimer` (`PostgresImportJobClaimer`) drive the asynchronous path. `ReprocessService` handles source invalidation and reimport. Every raw record produced is an intermediate `RawImportedTransaction`, hashed for idempotency before it becomes a `CanonicalTransaction`.

---

### 🎯 Matching Engine

`MatchingEngine` runs `IMatchingStrategy` implementations in `MatchingRule.Priority` order inside a `MatchingContext`.

| Strategy | Class | Logic |
|----------|-------|-------|
| Deterministic | `DeterministicMatchingStrategy` | Exact `ReferenceDoc` match scores 1.0; amount + date within tolerance scores 0.95 |
| Fuzzy | `FuzzyMatchingStrategy` | Weighted blend: description similarity 60% (`StringSimilarity`), amount proximity 25%, date proximity 15% |

Supporting classes: `AmountComparer` (tolerance and `matchOppositeSigns` handling), `DivergenceReasonAnalyzer` (assigns a `DivergenceReason` when nothing matches), `IMatchingRunGuard` / `PostgresMatchingRunGuard` (PostgreSQL advisory lock ensuring one matching run per company at a time — a second concurrent call gets **409**).

Pairs scoring ≥ 0.98 are auto-approved (`MatchCandidateStatus.AutoApproved`); the rest become `PendingReview` candidates; transactions with no candidate at all become a `Divergence`.

---

### ✅ Workflow — Approval & Decisions

`ApprovalWorkflowService` (`IApprovalWorkflowService`) implements the human-in-the-loop side of reconciliation.

| Capability | Detail |
|-----------|--------|
| Assignment | A `Divergence` is assigned to a specific user for review |
| Decision types | `AcceptSuggestion`, `ManualMatch`, `MarkNotReconcilable` (`ApprovalDecisionType`) |
| Authorization | Decision is always attributed to the authenticated caller; `userId` is never accepted in the request body |
| Approval limit | `Approver` role is bound by `ApprovalLimitAmount` (null = unlimited); out-of-limit attempts return 403 |

---

### 📝 Audit & Reports

| Service | Responsibility |
|---------|----------------|
| `AuditService` | Records an audit event for each import, match, assignment and decision; archived copies carry a SHA-256 hash. |
| `AuditArchiveService` | Copies a date range of audit events to a JSON Lines file (`FileSystemAuditArchiveStore`), records a SHA-256 hash, marks each event `ArchivedAtUtc` |
| `ReportService` | Reconciliation rate, divergence aging, per-user decision history, audit export |

Archiving is per-event, not per-window: a late-arriving event inside an already-archived period is caught on the next pass rather than silently skipped.

---

### 💱 Currency & Retention

`CurrencyConversionService` (`ICurrencyConversionService`) converts using the `ExchangeRate` stored for the transaction's own date — never today's rate — so a reconciliation stays reproducible. Cross-currency matching (`crossCurrency: true` on a rule) converts both sides to the company's base currency before comparing; a foreign-currency transaction with no rate for its date becomes a `Divergence` with reason `CurrencyMismatch` rather than being matched blindly.

`RetentionService` / `RetentionWorker` purge only revoked/expired refresh tokens and finished import jobs, on a configurable horizon (`RefreshTokenDays`, `ImportJobDays`). `AuditEventDays: 0` is the default and disables audit purging entirely, since compliance evidence should never disappear without an explicit business policy.

---

### 🗄️ Infrastructure — Persistence & Auth

| Component | Role |
|-----------|------|
| `FinancialEngineDbContext` | EF Core context; global query filters apply `CompanyId` isolation automatically when `ICompanyContext` carries a tenant |
| `EfRepository<T>` | Generic `IRepository<T>` implementation, the only place the Application layer touches EF Core indirectly |
| `EntityConfigurations` | Fluent API mappings for all entities |
| Migrations (8) | `InitialCreate` → `FixTransactionDateColumnType` → `AddUserRolesAndApprovalLimits` → `AddUserPasswordHash` → `AddRefreshTokensAndLoginLockout` → `AddImportJobs` → `AddAuditArchives` → `AddAuditEventArchivedMark` |
| `JwtTokenIssuer` | Issues access (60 min) and refresh (7 days) tokens |
| `Pbkdf2PasswordHasher` | PBKDF2-based password hashing (`IPasswordHasher`) |
| `DatabaseSeeder` | Creates the first `Admin` user on empty startup, from `SeedAdmin` configuration |
| `DependencyInjection.cs` | `AddFinancialEngineInfrastructure()` — single composition-root extension method |

---

### 🌐 Api — Controllers & Middleware

12 controllers under `api/[controller]`: `Auth`, `Companies`, `Divergences`, `ExchangeRates`, `Import`, `MatchCandidates`, `MatchingRules`, `Reports`, `Sources`, `Transactions`, `Users`, plus matching-run endpoints on `Transactions`/`Divergences`. Pipeline order in `Program.cs`: HTTPS redirect → `RequestContextMiddleware` (correlation id) → `ExceptionHandlingMiddleware` → rate limiter → authentication → `CompanyContextMiddleware` (tenant resolution) → authorization → controllers → `/health`.

---

</details>

## 💼 Business Rules

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### 🔐 Authentication & Session Rules

| # | Rule | Enforcement |
|---|------|-------------|
| BR-01 | Every endpoint requires a bearer token except `POST /api/auth/login` and `GET /health` | `[Authorize]` by default via `AddAuthorization()` |
| BR-02 | An account locks after `MaxFailedLoginAttempts` (default 5) consecutive failures | `AuthService`, `LockoutMinutes` (default 15) |
| BR-03 | Login is additionally rate-limited per source IP (default 10/min) | `AddRateLimiter` fixed-window policy, returns 429 |
| BR-04 | A successful login resets the failure counter | `AuthService.Login` |
| BR-05 | Refresh tokens are rotated: each renewal revokes the token just used | `AuthService.Refresh` |
| BR-06 | Reuse of an already-revoked refresh token revokes **every** session of that user | `AuthService.Refresh` — leak-detection response |
| BR-07 | A newly-seeded admin is flagged `mustChangePassword: true` | `DatabaseSeeder` |

### 🏢 Multi-Tenancy Rules

| # | Rule | Enforcement |
|---|------|-------------|
| BR-08 | The active company always comes from the JWT claim, never from a client parameter | `CompanyContextMiddleware` |
| BR-09 | `X-Company-Id` header override is honored only for `Admin` users without a fixed company | `CompanyContextMiddleware` |
| BR-10 | Without a resolved company context, no tenant filter is applied (internal jobs, admin ops) | `FinancialEngineDbContext` global query filter |
| BR-11 | Deliberate cross-company queries require explicit `IgnoreQueryFilters()` | `FinancialEngineDbContext` |

### 📥 Import Rules

| # | Rule | Enforcement |
|---|------|-------------|
| BR-12 | Reimporting an identical record is a no-op, detected by SHA-256 hash | `ImportService` / `RawImportedTransaction` hashing |
| BR-13 | An inactive `Source` (`active: false`) refuses new imports, sync or async | `ImportService`, `ImportJobService` |
| BR-14 | Invalidating a source deletes only its **unreconciled** transactions and their divergences | `ReprocessService` |
| BR-15 | Async import jobs stuck in `Running` past `StaleJobMinutes` are requeued on startup | `ImportJobWorker` |
| BR-16 | Job claiming uses `FOR UPDATE SKIP LOCKED` so no two instances process the same job | `PostgresImportJobClaimer` |

### 🎯 Matching & Approval Rules

| # | Rule | Enforcement |
|---|------|-------------|
| BR-17 | A matching run is exclusive per company; a concurrent second run returns 409 | `PostgresMatchingRunGuard` — PostgreSQL advisory lock |
| BR-18 | Pairs scoring ≥ 0.98 are auto-approved; the rest are pending candidates | `MatchingEngine` |
| BR-19 | A transaction in a foreign currency with no exchange rate for its date is never matched blindly | `CurrencyConversionService` → `DivergenceReason.CurrencyMismatch` |
| BR-20 | A decision is always attributed to the authenticated caller, not a body parameter | `ApprovalWorkflowService`, `DivergencesController` |
| BR-21 | An `Approver` cannot decide beyond their `ApprovalLimitAmount` | `ApprovalWorkflowService` — returns 403 with reason |
| BR-22 | Deactivating a user revokes their active sessions immediately | `UsersController` / `AuthService` |
| BR-23 | An `Admin` cannot deactivate themselves | `UsersController` |

---

</details>

## ✅ Functional Requirements

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| **RF-01** | The system shall authenticate users via `POST /api/auth/login` and issue access + refresh tokens | 🔴 High | ✅ Implemented |
| **RF-02** | The system shall rotate refresh tokens on every `POST /api/auth/refresh` | 🔴 High | ✅ Implemented |
| **RF-03** | The system shall let a user change their own password and end other sessions | 🟡 Medium | ✅ Implemented |
| **RF-04** | The system shall import bank statements in CSV, OFX and MT940 formats | 🔴 High | ✅ Implemented |
| **RF-05** | The system shall import ERP data in JSON format | 🔴 High | ✅ Implemented |
| **RF-06** | The system shall import Brazilian e-invoices (NF-e) in XML format | 🟡 Medium | ✅ Implemented |
| **RF-07** | The system shall reject duplicate imports via content hashing | 🔴 High | ✅ Implemented |
| **RF-08** | The system shall support asynchronous import jobs for submitted files and return 202 | Medium | Implemented |
| **RF-09** | The system shall expose import job status via `GET /api/import/jobs/{id}` | 🟡 Medium | ✅ Implemented |
| **RF-10** | The system shall run deterministic matching before fuzzy matching | 🔴 High | ✅ Implemented |
| **RF-11** | The system shall compute a fuzzy match score from description, amount and date | 🔴 High | ✅ Implemented |
| **RF-12** | The system shall auto-approve match candidates scoring ≥ 0.98 | 🟡 Medium | ✅ Implemented |
| **RF-13** | The system shall create a `Divergence` for any unmatched transaction | 🔴 High | ✅ Implemented |
| **RF-14** | The system shall allow assigning a divergence to a specific user | 🔴 High | ✅ Implemented |
| **RF-15** | The system shall allow deciding a divergence (accept / manual match / not reconcilable) | 🔴 High | ✅ Implemented |
| **RF-16** | The system shall enforce approval limits by role | 🟡 Medium | ✅ Implemented |
| **RF-17** | The system shall support cross-currency matching using stored exchange rates | 🟡 Medium | ✅ Implemented |
| **RF-18** | The system shall isolate all queries by company via the JWT-derived tenant | 🔴 High | ✅ Implemented |
| **RF-19** | The system shall record an audit event for every relevant action | High | Implemented |
| **RF-20** | The system shall export audit events for a date range | 🟡 Medium | ✅ Implemented |
| **RF-21** | The system shall archive audit events to a durable file store with hash verification | 🟡 Medium | ✅ Implemented |
| **RF-22** | The system shall support automatic scheduled audit archiving | 🟢 Low | ✅ Implemented |
| **RF-23** | The system shall purge only revoked/expired refresh tokens and finished import jobs | 🟢 Low | ✅ Implemented |
| **RF-24** | The system shall report the automatic reconciliation rate per company | 🟡 Medium | ✅ Implemented |
| **RF-25** | The system shall paginate all list endpoints, capping page size at 200 | 🟡 Medium | ✅ Implemented |

---

</details>

## ⚡ Non-Functional Requirements

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| ID | Category | Requirement | Target |
|----|----------|-------------|--------|
| **RNF-01** | ⚡ Performance | Deterministic matching pass is O(n) per priority-ordered rule | linear per rule, indexed lookups |
| **RNF-02** | 🔐 Security | JWT signing key must be at least 32 bytes; app refuses to start otherwise | enforced in `Program.cs` at boot |
| **RNF-03** | 🔐 Security | Passwords hashed with PBKDF2, never stored in plain text | `Pbkdf2PasswordHasher` |
| **RNF-04** | 🔐 Security | Login endpoint rate-limited per IP | 10 requests/minute default |
| **RNF-05** | 🧱 Reliability | Import jobs survive application restarts | job table is the queue, not memory |
| **RNF-06** | 🧱 Reliability | No file is processed twice across instances | `FOR UPDATE SKIP LOCKED` |
| **RNF-07** | 🧱 Reliability | Matching runs cannot race within the same company | PostgreSQL advisory lock, cross-instance |
| **RNF-08** | 📊 Observability | Every response carries `X-Correlation-Id` | `RequestContextMiddleware` |
| **RNF-09** | 📊 Observability | Core counters exposed via the standard .NET `Meter` API | `EngineMetrics`, exporter-agnostic |
| **RNF-10** | 🔐 Compliance | Audit events are never silently deleted; purge requires explicit config | `AuditEventDays: 0` default |
| **RNF-11** | 🔐 Compliance | Archived audit copies are hash-verifiable | SHA-256 per archive file |
| **RNF-12** | 🌍 Portability | Runs identically via `docker compose up` or local `dotnet run` | `docker-compose.yml` + documented env vars |
| **RNF-13** | 🧪 Testability | Application layer has zero direct EF Core dependency | `IRepository<T>` abstraction |
| **RNF-14** | 🧪 Testability | API integration tests run against an isolated `WebApplicationFactory` | `ApiTestFactory` |
| **RNF-15** | 📦 Maintainability | Solution enforces a strict inward dependency direction | 4-project layering, `Domain.csproj` has no references |
| **RNF-16** | ⚙️ Configurability | Retention and worker intervals are externally configurable | `appsettings.json` sections `Retention`, `ImportWorker`, `Auth` |

---

</details>

## 🗄️ Data Model

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Entity-Relationship Diagram

```mermaid
erDiagram
    COMPANY ||--o{ SOURCE : "owns"
    COMPANY ||--o{ CANONICAL_TRANSACTION : "scopes"
    COMPANY ||--o{ MATCHING_RULE : "configures"
    COMPANY ||--o{ APPLICATION_USER : "employs"
    SOURCE ||--o{ RAW_TRANSACTION : "produces"
    SOURCE ||--o{ IMPORT_JOB : "queues"
    RAW_TRANSACTION ||--|| CANONICAL_TRANSACTION : "normalizes to"
    CANONICAL_TRANSACTION ||--o{ MATCH_CANDIDATE : "participates in"
    MATCHING_RULE ||--o{ MATCH_CANDIDATE : "generates"
    CANONICAL_TRANSACTION ||--o| DIVERGENCE : "raises"
    DIVERGENCE ||--o{ APPROVAL_DECISION : "resolved by"
    APPLICATION_USER ||--o{ APPROVAL_DECISION : "makes"
    APPLICATION_USER ||--o{ REFRESH_TOKEN : "holds"
    APPLICATION_USER ||--o{ AUDIT_EVENT : "triggers"
    AUDIT_EVENT }o--o| AUDIT_ARCHIVE : "copied into"
    EXCHANGE_RATE }o--|| COMPANY : "converts for"

    COMPANY {
        guid Id
        string Name
        string TaxId
        string BaseCurrencyCode
    }
    SOURCE {
        guid Id
        guid CompanyId
        int Type "SourceType enum"
        string ConfigJson
        bool Active
    }
    CANONICAL_TRANSACTION {
        guid Id
        guid CompanyId
        guid SourceId
        decimal Amount
        string CurrencyCode
        date TransactionDate
        string Description
        string ReferenceDoc
        string Hash "SHA-256 idempotency key"
    }
    MATCHING_RULE {
        guid Id
        guid CompanyId
        int Type "Deterministic | Fuzzy"
        string ConfigJson "tolerance, minScore, crossCurrency"
        int Priority
        bool Active
    }
    MATCH_CANDIDATE {
        guid Id
        guid TransactionAId
        guid TransactionBId
        decimal Score
        guid RuleId
        int Status "PendingReview | AutoApproved | ManuallyApproved | Rejected"
    }
    DIVERGENCE {
        guid Id
        guid TransactionId
        int Reason "NoCandidate | MultipleCandidates | AmountOutOfTolerance | CurrencyMismatch | DateOutOfTolerance"
        int Status "Open | InReview | Resolved | NotReconcilable"
        guid AssignedTo
    }
    APPROVAL_DECISION {
        guid Id
        guid DivergenceId
        guid UserId
        int Decision "AcceptSuggestion | ManualMatch | MarkNotReconcilable"
        datetime DecidedAt
        string Notes
    }
    APPLICATION_USER {
        guid Id
        string Name
        string Email
        string PasswordHash
        int Role "Viewer | Analyst | Approver | Admin"
        decimal ApprovalLimitAmount "nullable"
        bool MustChangePassword
        bool Active
    }
    IMPORT_JOB {
        guid Id
        guid SourceId
        int Status "Queued | Running | Completed | Failed"
        int TotalParsed
        int Imported
        int Duplicates
    }
    AUDIT_EVENT {
        guid Id
        string EntityType
        guid EntityId
        string Action
        guid UserId
        datetime Timestamp
        string DetailsJson
        bool ArchivedAtUtc "nullable marker"
    }
    EXCHANGE_RATE {
        string CurrencyCode
        string BaseCurrencyCode
        date Date
        decimal RateToBase
    }
```

### Multi-Tenancy Isolation Model

| Mechanism | Detail |
|-----------|--------|
| Filter source | `ICompanyContext`, populated by `CompanyContextMiddleware` from the JWT claim or an admin-only `X-Company-Id` header |
| Enforcement point | EF Core global query filter in `FinancialEngineDbContext` — applies to every multi-tenant `DbSet` |
| Escape hatch | `IgnoreQueryFilters()`, used only by internal jobs and explicitly cross-company admin operations |
| Absent context | No filter applied — reserved for background workers operating across companies |

### Configuration Keys (`appsettings.json`)

| Section | Key | Default | Purpose |
|---------|-----|---------|---------|
| `Jwt` | `SigningKey` / `Issuer` / `Audience` | — (required, ≥32 bytes) | Token signing and validation |
| `ConnectionStrings` | `Postgres` | — (required from environment or secret manager) | PostgreSQL connection; the repository has no default password |
| `SeedAdmin` | `Email` / `Password` | — | First administrator created on empty database |
| `Auth` | `MaxFailedLoginAttempts` / `LockoutMinutes` / `LoginRateLimitPerMinute` | 5 / 15 / 10 | Brute-force protection |
| `ImportWorker` | `PollSeconds` / `StaleJobMinutes` | 10 / 30 | Async import worker cadence and stale-job recovery |
| `Retention` | `RefreshTokenDays` / `ImportJobDays` / `AuditEventDays` / `AutoArchiveAudit` / `AuditArchiveLagDays` / `AuditArchivePath` | 30 / 90 / 0 / — / — / — | Data lifecycle policy |

---

</details>

## 🔄 System Flows

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Async Import Flow

```mermaid
sequenceDiagram
    autonumber
    participant C as 👤 Client
    participant API as 🌐 ImportController
    participant Q as 🗄️ ImportJob (Postgres)
    participant W as ⚙️ ImportJobWorker
    participant P as 📥 ISourceImporter

    C->>API: POST /api/import/{sourceId}/async (file)
    API->>Q: INSERT ImportJob (Queued)
    API-->>C: 202 Accepted {id, status: Queued}
    loop every PollSeconds
        W->>Q: SELECT ... FOR UPDATE SKIP LOCKED
        Q-->>W: claimed job
        W->>Q: UPDATE status = Running
        W->>P: Parse(file)
        P-->>W: RawImportedTransaction[]
        W->>W: Hash + dedupe + persist CanonicalTransaction
        W->>Q: UPDATE status = Completed (parsed, imported, duplicates)
    end
    C->>API: GET /api/import/jobs/{id}
    API-->>C: {status: Completed, totalParsed, imported, duplicates}
```

### Matching Run Flow

```mermaid
flowchart TD
    START([POST /matching/run/companyId]) --> LOCK{Advisory lock\nfree for company?}
    LOCK -- No --> C409([409 Conflict])
    LOCK -- Yes --> RULES[Load active MatchingRule\nordered by Priority]
    RULES --> DET{Deterministic\nrule?}
    DET -- Yes --> DETMATCH[Exact key / tolerance\ncompare]
    DET -- No --> FUZZY[Fuzzy strategy\ndescription+amount+date]
    DETMATCH --> SCORE{Score >= 0.98?}
    FUZZY --> SCORE
    SCORE -- Yes --> AUTO[MatchCandidate\nAutoApproved]
    SCORE -- Partial --> PENDING[MatchCandidate\nPendingReview]
    SCORE -- No match --> DIVERGE[Divergence created\nwith Reason]
    AUTO --> UNLOCK
    PENDING --> UNLOCK
    DIVERGE --> UNLOCK[Release advisory lock]
    UNLOCK --> DONE([Run summary returned])

    style START fill:#1565C0,color:#fff
    style DONE fill:#2E7D32,color:#fff
    style C409 fill:#B71C1C,color:#fff
    style DIVERGE fill:#BF360C,color:#fff
```

### Refresh Token Rotation Flow

```mermaid
sequenceDiagram
    autonumber
    participant U as 👤 User
    participant A as 🔐 AuthController
    participant S as ⚙️ AuthService
    participant DB as 🗄️ RefreshToken table

    U->>A: POST /auth/refresh {refreshToken}
    A->>S: Refresh(refreshToken)
    S->>DB: Lookup token
    alt Token already revoked
        S->>DB: Revoke ALL tokens for user
        S-->>A: 401 — session compromised
    else Token valid and active
        S->>DB: Revoke this token
        S->>DB: Insert new refresh token
        S-->>A: {accessToken, refreshToken}
    end
    A-->>U: Response
```

### Divergence Decision State Machine

```mermaid
stateDiagram-v2
    [*] --> Open: Divergence created
    Open --> InReview: Assigned to user
    InReview --> Resolved: AcceptSuggestion / ManualMatch
    InReview --> NotReconcilable: MarkNotReconcilable
    InReview --> Open: Unassigned / reset
    Resolved --> [*]
    NotReconcilable --> [*]
```

### Audit Archival Flow

```mermaid
flowchart LR
    TICK([Daily worker tick]) --> WINDOW[Compute window\nnow - AuditArchiveLagDays]
    WINDOW --> COPY[Copy AuditEvent rows\nto JSON Lines file]
    COPY --> HASH[Compute SHA-256\nof archive content]
    HASH --> MARK[Mark each event\nArchivedAtUtc]
    MARK --> PURGE{AuditEventDays > 0?}
    PURGE -- Yes --> DELETE[Delete archived events\nolder than horizon]
    PURGE -- No --> KEEP[Keep all events\ndefault policy]

    style TICK fill:#1565C0,color:#fff
    style DELETE fill:#BF360C,color:#fff
    style KEEP fill:#2E7D32,color:#fff
```

---

</details>

## 🔐 Security

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Implemented Controls

| Control | Implementation | Effect |
|---------|---------------|--------|
| 🔐 **JWT Bearer authentication** | `AddJwtBearer` with full validation (issuer, audience, lifetime, signing key) | Every non-public endpoint requires a valid, unexpired token |
| 🚫 **Mandatory strong signing key** | `Program.cs` throws at startup if `Jwt:SigningKey` is missing or under 32 bytes | Eliminates weak-secret deployments by construction |
| 🔁 **Refresh token rotation with leak detection** | `AuthService.Refresh` | Reuse of a revoked token nukes all sessions of that user |
| 🚦 **Login rate limiting** | Fixed-window limiter keyed by remote IP, 429 on excess | Slows credential-stuffing and email-enumeration attempts |
| 🔒 **Account lockout** | `MaxFailedLoginAttempts` / `LockoutMinutes` | Stops targeted brute force on a single account |
| 🏢 **Tenant isolation by construction** | EF Core global query filter keyed by JWT-derived `CompanyId` | Non-admin callers cannot cross companies; the `X-Company-Id` override is admin-only |
| 🧾 **Server-attributed decisions** | `userId` never accepted from the request body for approval decisions | Prevents impersonation in the audit trail |
| 🔑 **PBKDF2 password hashing** | `Pbkdf2PasswordHasher` | No plain-text or reversibly-encrypted passwords at rest |
| `AuditService` | Records an audit event for each import, match, assignment and decision; archived copies carry a SHA-256 hash. |
| 🌐 **HTTPS redirection** | `app.UseHttpsRedirection()` | Discourages plaintext transport in non-dev environments |

### Known Security Limitations

> [!WARNING]
> These are current, honest gaps. Review them before exposing the API beyond a trusted internal network.

| Limitation | Risk | Mitigation path |
|------------|------|-----------------|
| 🔓 **JWT has no built-in revocation list** | A stolen access token remains valid until its 60-minute expiry | Introduce a short-lived token + server-side deny-list, or reduce token lifetime |
| 🐘 **Advisory locks are session-scoped** | An abrupt connection drop mid-run could, in rare cases, leave a run appearing locked briefly | Pair with a lock timeout / heartbeat check |
| 🧪 **`InMemory` EF provider used in tests** | Some PostgreSQL-specific behaviors (advisory locks, `FOR UPDATE SKIP LOCKED`) are not exercised by every in-memory test | Complement with a container-based Postgres test suite for those paths |
| 🌱 **Compose requires local secrets** | The stack has no committed password defaults and binds host ports to loopback | Copy `.env.example` to `.env`, set unique values, and keep `.env` private |
| 📄 **`ConfigJson` fields are free-form strings** | Malformed JSON in `Source.ConfigJson` or `MatchingRule.ConfigJson` fails at parse time, not at save time | Add schema validation on write, per `SourceType`/`MatchingRuleType` |
| Upload limits | The API has no explicit per-file/body limit; async imports copy files to staging, so host/proxy limits alone may allow excessive memory or disk use (M2). | Enforce an application limit before parsing or staging and return 413. |
| Concurrent financial writes | Duplicate fingerprint checks and divergence decisions can race when concurrent requests pass their initial reads (M5). | Add a unique (CompanyId, Hash) constraint and conditional transactional state transitions. |
| 🗂️ **Audit archive files live on the configured file system path** | An ephemeral container volume for `Retention:AuditArchivePath` archives nothing durably | Document already warns for this; enforce with a startup check against a durable mount |
| 🔍 **No field-level encryption for PII in `ApplicationUser`** | Email and name are stored in clear text in the database | Acceptable for the current scope; add column-level encryption if regulatory scope expands |

---

</details>

## 🚀 Installation & Execution

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Prerequisites

```bash
# .NET 8 SDK
dotnet --version        # expect 8.x

# Docker + Docker Compose (for the containerized path)
docker --version
docker compose version
```

### Build

```bash
# Restore and build the whole solution
dotnet build MSRFinancialEngine.slnx

# Build a single project
dotnet build src/MSRFinancialEngine.Api/MSRFinancialEngine.Api.csproj
```

### Execution

**Option 1 — everything in containers**

```bash
# Copy .env.example to .env and set all three values before starting.
cp .env.example .env
docker compose up --build
# API:     http://localhost:8080
# Swagger: http://localhost:8080/swagger
```

**Option 2 — Postgres in a container, API local**

```bash
# Set POSTGRES_PASSWORD in .env before starting Postgres.
cp .env.example .env
docker compose up -d postgres

# Set these in the shell running the API; use the same DB password as in .env.
export ConnectionStrings__Postgres="Host=localhost;Port=5432;Database=msr_financial_engine;Username=msr_user;Password=<POSTGRES_PASSWORD>"
export Jwt__SigningKey="<unique-random-value-of-at-least-32-bytes>"
export SEED_ADMIN_PASSWORD="<unique-strong-admin-password>"
export SeedAdmin__Password="$SEED_ADMIN_PASSWORD"

dotnet run --project src/MSRFinancialEngine.Api
```

Migrations apply automatically on startup (`db.Database.Migrate()` in `Program.cs`). On the very first run, if no user exists, an `Admin` is seeded from `SeedAdmin:Email` / `SeedAdmin:Password`, flagged `mustChangePassword: true`.

The Compose ports are bound to `127.0.0.1`. See [local secret setup](docs/security.md) before starting the stack.

### First Login

```bash
BASE=http://localhost:8080/api

TOKEN=$(curl -s -X POST $BASE/auth/login -H "Content-Type: application/json" \
  -d "{\"email\":\"admin@msrfinancialengine.local\",\"password\":\"$SEED_ADMIN_PASSWORD\"}" | jq -r .accessToken)

curl $BASE/transactions -H "Authorization: Bearer $TOKEN"
```

### Dotnet Targets

| Command | Purpose |
|---------|---------|
| `dotnet build MSRFinancialEngine.slnx` | Build every project in the solution |
| `dotnet run --project src/MSRFinancialEngine.Api` | Run the API locally |
| `dotnet test` | Run the full xUnit suite |
| `dotnet ef migrations add <Name> -p src/MSRFinancialEngine.Infrastructure -s src/MSRFinancialEngine.Api` | Add a new EF Core migration |
| `docker compose up --build` | Build and run Postgres + API in containers |
| `docker compose up -d postgres` | Start only the database |

### Build Configuration

| Setting | Value | Declared in |
|---------|-------|-------------|
| `TargetFramework` | `net8.0` | every `.csproj` |
| `Nullable` / `ImplicitUsings` | `enable` | every `.csproj` |
| Docker image (API) | multi-stage, `src/MSRFinancialEngine.Api/Dockerfile` | `docker-compose.yml` |
| Postgres image | `postgres:16-alpine` | `docker-compose.yml` |
| `ASPNETCORE_URLS` (container) | `http://+:8080` | `docker-compose.yml` |
| `InternalsVisibleTo` | `MSRFinancialEngine.Tests` | `MSRFinancialEngine.Api.csproj` |

---

</details>

## 🧪 Automated Tests

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Test Architecture

```mermaid
flowchart TB
    subgraph UNIT["🧪 Unit Tests"]
        M["Matching/*\nAmountComparer · StringSimilarity\nDeterministic · Fuzzy strategies"]
        IMP["Import/*\nCsv · Ofx · Mt940 · ErpJson · NfeXml"]
        CUR["Currency/*\nCurrencyConversionServiceTests"]
    end
    subgraph INTEG["🔗 Integration Tests"]
        API["Api/*\nApiTestFactory (WebApplicationFactory)\nAuthentication · Sessions · RateLimit"]
        MULTI["MultiCompany/*\nCompanyIsolationTests"]
        WF["Workflow/*\nApprovalWorkflowServiceTests"]
        AUD["Audit/*, Reports/*, Retention/*"]
    end
    subgraph RUNNER["⚙️ Execution"]
        XU["xUnit 2.5.3"]
        MEM["EF Core InMemory"]
        WAF["Mvc.Testing WebApplicationFactory"]
    end

    UNIT --> XU
    INTEG --> XU
    INTEG --> WAF --> MEM

    style UNIT fill:#1e3a5f,color:#fff
    style INTEG fill:#1a3a1a,color:#fff
    style RUNNER fill:#3a2a1a,color:#fff
```

### Test Suite Overview

| Directory | Focus | Example files |
|-----------|-------|----------------|
| `tests/.../Api/` | HTTP-level integration | `AuthenticationTests`, `ChangePasswordTests`, `LoginRateLimitTests`, `TokenRotationChainTests`, `SessionLifecycleTests`, `UserManagementTests` |
| `tests/.../Matching/` | Matching algorithms and concurrency | `DeterministicMatchingStrategyTests`, `FuzzyMatchingStrategyTests`, `MatchingConcurrencyTests`, `CrossCurrencyMatchingTests` |
| `tests/.../Import/` | Parser correctness per format | `CsvBankStatementImporterTests`, `OfxBankStatementImporterTests`, `Mt940BankStatementImporterTests`, `NfeXmlImporterTests`, `ErpJsonImporterTests` |
| `tests/.../Workflow/` | Approval decisions and limits | `ApprovalWorkflowServiceTests`, `ApprovalAuthorizationTests` |
| `tests/.../Audit/` | Archival correctness | `AuditArchiveServiceTests`, `ScheduledArchivingTests` |
| `tests/.../MultiCompany/` | Tenant isolation | `CompanyIsolationTests` |
| `tests/.../Currency/`, `Reports/`, `Retention/` | Conversion, reporting, purge policy | `CurrencyConversionServiceTests`, `ReportServiceTests`, `RetentionServiceTests` |

38 C# test source files total across unit and integration suites.

### Running the Tests

```bash
# Full suite
dotnet test

# A single project
dotnet test tests/MSRFinancialEngine.Tests/MSRFinancialEngine.Tests.csproj

# Filter by trait or name
dotnet test --filter "FullyQualifiedName~Matching"
```

### Manual Acceptance Checklist

| # | Scenario | Expected result |
|---|----------|-----------------|
| 1 | `docker compose up --build` | API healthy at `:8080/health`, Swagger reachable |
| 2 | Login with seeded admin | `accessToken` + `refreshToken` returned, `mustChangePassword: true` |
| 3 | Change password | Old password rejected on next login, other sessions ended |
| 4 | Import the same CSV twice sequentially | Second import reports `duplicates` equal to the row count |
| 5 | Run matching twice concurrently for the same company | Second call returns 409 |
| 6 | Create a divergence, assign, decide `ManualMatch` | Divergence transitions to `Resolved` |
| 7 | Approver exceeds `ApprovalLimitAmount` | 403 with an explanatory message |
| 8 | Cross-company access via `X-Company-Id` as a non-admin | Ignored; own company data only |
| 9 | Archive an audit period, then verify | Verification confirms the stored hash matches |
| 10 | Deactivate a user | Their active sessions stop working immediately |

---

</details>

## 📊 Metrics & Monitoring

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Codebase Metrics

| Metric | Value |
|--------|-------|
| Solution projects | 5 (`Domain`, `Application`, `Infrastructure`, `Api`, `Tests`) |
| Source `.cs` files (`src/`) | 102 (including migrations) |
| Test `.cs` files | 38 |
| API controllers | 12 |
| Domain entities | 14 |
| Domain enums | 7 |
| `ISourceImporter` implementations | 5 |
| `IMatchingStrategy` implementations | 2 |
| EF Core migrations | 8 |
| Background workers | 2 (`ImportJobWorker`, `RetentionWorker`) |

### Runtime Signals (via `EngineMetrics` / `Meter("MSRFinancialEngine")`)

| Metric | What it indicates |
|--------|--------------------|
| `msr.transactions.imported` | Normalized volume per company |
| `msr.transactions.auto_reconciled` | Work the engine saved the team |
| `msr.divergences.created` | Size of the manual review queue being generated |
| `msr.decisions.recorded` | Manual decisions, by type |
| `msr.exchange_rates.missing` | Missing FX rates blocking cross-currency matches |
| `msr.matching.duration` | Duration of matching engine runs |

> [!NOTE]
> `OpenTelemetry.Exporter.OpenTelemetryProtocol` and `OpenTelemetry.Api` are deliberately **not** dependencies: every published version carries known advisories ([GHSA-4625-4j76-fww9](https://github.com/advisories/GHSA-4625-4j76-fww9), [GHSA-g94r-2vxg-569j](https://github.com/advisories/GHSA-g94r-2vxg-569j)). Metrics remain collectible via the standard .NET `Meter` API using an out-of-process OpenTelemetry Collector or a custom `MeterListener`.

### Useful Diagnostic Commands

```bash
# Health check (app + Postgres connectivity)
curl -s http://localhost:8080/health

# Trace a single request end-to-end
curl -D - $BASE/transactions -H "Authorization: Bearer $TOKEN" \
  -H "X-Correlation-Id: request-12345"

# Inspect Postgres directly (via the compose container)
docker exec -it msr-financial-engine-postgres psql -U msr_user -d msr_financial_engine \
  -c "SELECT status, count(*) FROM \"ImportJobs\" GROUP BY status;"

# Tail API container logs
docker logs -f msr-financial-engine-api
```

### Standardized Result / Status Codes

| Code | Meaning | Where |
|------|---------|-------|
| `200 OK` | Successful read/update | Most `GET`/`PUT` |
| `201 Created` | Resource created | `POST /companies`, `/sources`, `/users`, ... |
| `202 Accepted` | Async import job queued | `POST /import/{sourceId}/async` |
| `400 Bad Request` | Validation failure | `ExceptionHandlingMiddleware` shape |
| `401 Unauthorized` | Missing/invalid/expired token, or leaked refresh token | JWT middleware, `AuthService` |
| `403 Forbidden` | Role/approval-limit/tenant violation | `ApprovalWorkflowService`, controllers |
| `409 Conflict` | Concurrent matching run for the same company | `PostgresMatchingRunGuard` |
| `429 Too Many Requests` | Login rate limit exceeded | `AddRateLimiter` "login" policy |

---

</details>

## ⚠️ Known Limitations

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

> [!IMPORTANT]
> This is a real, working reconciliation engine, but several production-hardening decisions are deliberately deferred and documented rather than silently skipped.

| Category | Issue | Status |
|----------|-------|--------|
| 📊 **Observability** | No bundled OpenTelemetry exporter, by deliberate choice (known CVEs upstream) | ➕ Intentional — collect via external collector / `MeterListener` |
| 🔓 **Token revocation** | No server-side deny-list for access tokens; only refresh tokens are revocable | ⚠️ Open — mitigated by a short 60-minute access-token lifetime |
| 📄 **Config validation** | `ConfigJson` fields are free-form; malformed JSON fails at first use, not at save time | ⚠️ Open — add schema validation per `SourceType`/`MatchingRuleType` |
| 🗂️ **Archive durability** | `Retention:AuditArchivePath` must be a durable volume; nothing prevents pointing it at ephemeral storage | ⚠️ Open — add a startup check |
| 🧪 **Test isolation** | Some suites use `EfCore.InMemory`, which does not exercise PostgreSQL-specific behavior (advisory locks, `SKIP LOCKED`) | ⚠️ Open — extend with a containerized Postgres test track |
| 🔐 **PII encryption** | User email/name stored in clear text | ⚠️ Open — column-level encryption if regulatory scope grows |
| Local secrets | Compose requires local POSTGRES_PASSWORD, JWT_SIGNING_KEY and SEED_ADMIN_PASSWORD; the repository defines no password defaults. | Keep .env private and use unique deployment values. |
| 🧾 **Queue technology** | `docs/architecture.md` still lists a message-queue decision (Channels vs. RabbitMQ vs. Azure Service Bus) as open | ✅ Fixed — resolved in code via the Postgres job-table queue (`FOR UPDATE SKIP LOCKED`) |
| 🌍 **Localization** | API messages and the architecture doc are primarily Portuguese | ➕ Intentional — domain and initial audience are Brazilian |
| 🧮 **Reporting depth** | `ReportService` covers reconciliation rate, aging and decisions, not yet trend/forecast analytics | ⬜ Planned |

> [!TIP]
> The single highest-value next step is adding access-token revocation (a short-lived deny-list keyed by `jti`), since it closes the one authentication gap not already covered by refresh-token rotation and leak detection.

</details>

---

<div align="center">

---

### 💹 MSR Financial Engine

*Reconcile everything, trust the audit trail.*

[![.NET 8](https://img.shields.io/badge/Built%20with-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/Data-PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Multi-tenant](https://img.shields.io/badge/Design-Multi--tenant-6A1B9A?style=flat-square)]()
[![Auditable](https://img.shields.io/badge/Trail-Hash-Verifiable%20Audit%20Archives-2E7D32?style=flat-square)]()

<br/>

```
"A reconciliation you cannot audit is just a guess with extra steps.
 Match what you can prove, and route the rest to a human."
```

</div>
