<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-Current-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-README__PT.md-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-Actual-C60B1E?style=for-the-badge)]()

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
      Motor de Reconciliación Financiera Multi-Fuente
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

> **Un motor de reconciliación financiera multi-tenant que ingiere extractos bancarios, exportaciones de ERP y facturas de**
> **fuentes heterogéneas, concilia transacciones automáticamente, y envía lo que no coincide a revisión humana.**

<br/>

![Controllers](https://img.shields.io/badge/Controllers-12-512BD4?style=flat-square)
![Import Formats](https://img.shields.io/badge/Import%20Formats-5-2496ED?style=flat-square)
![Test Files](https://img.shields.io/badge/Test%20Files-38-5C2D91?style=flat-square)
![Migrations](https://img.shields.io/badge/EF%20Migrations-8-336791?style=flat-square)
![Projects](https://img.shields.io/badge/Solution%20Projects-5-512BD4?style=flat-square)

</div>

---

## 📑 Tabla de Contenidos

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ Sistema**
- [Visión General](#-visión-general)
- [Arquitectura del Sistema](#-arquitectura-del-sistema)
- [Stack Tecnológico](#-stack-tecnológico)
- [Patrones de Diseño](#-patrones-de-diseño-aplicados)
- [Estructura del Proyecto](#-estructura-del-proyecto)

**📦 Módulos**
- [Domain](#-domain--entidades--enums)
- [Application — Import](#-import--ingesta-de-fuentes)
- [Application — Matching](#-matching-engine)
- [Application — Workflow](#-workflow--aprobación--decisiones)
- [Application — Audit & Reports](#-audit--reports)
- [Application — Currency & Retention](#-currency--retention)
- [Infrastructure](#-infrastructure--persistencia--auth)
- [Api](#-api--controllers--middleware)

</td>
<td valign="top" width="50%">

**💼 Negocio**
- [Reglas de Negocio](#-reglas-de-negocio)
- [Requisitos Funcionales](#-requisitos-funcionales)
- [Requisitos No Funcionales](#-requisitos-no-funcionales)

**📐 Diseño**
- [Modelo de Datos](#-modelo-de-datos)
- [Flujos del Sistema](#-flujos-del-sistema)
- [Flujo de Importación Asíncrona](#async-import-flow)
- [Flujo de Matching](#matching-run-flow)
- [Rotación de Refresh Token](#refresh-token-rotation-flow)

**🔐 Seguridad & Operación**
- [Seguridad](#-seguridad)
- [Instalación & Ejecución](#-instalación--ejecución)
- [Pruebas Automatizadas](#-pruebas-automatizadas)
- [Métricas & Monitoreo](#-métricas--monitoreo)
- [Limitaciones Conocidas](#-limitaciones-conocidas)

</td>
</tr>
</table>

---

</details>

## 🌟 Visión General

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

**MSR Financial Engine** es una Web API en .NET 8 / ASP.NET Core que ingiere extractos bancarios, exportaciones de ERP y facturas electrónicas de fuentes heterogéneas, normaliza todo en un único modelo de transacción canónico, y las concilia automáticamente mediante una combinación de **reglas determinísticas** y **coincidencia difusa (fuzzy matching)**. Todo lo que el motor no pueda conciliar con confianza se convierte en una `Divergence` enviada a un revisor humano, con un registro de auditoría completo detrás de cada decisión automática y manual.

El sistema está construido **multi-tenant y multi-moneda desde la primera migración**: cada entidad transaccional lleva un `CompanyId`, el aislamiento se aplica de forma centralizada mediante filtros globales de consulta de EF Core en lugar de por convención en cada consulta, y la conversión de moneda siempre usa la tasa de cambio histórica registrada para la fecha de la transacción, nunca la tasa actual, de modo que una reconciliación siga siendo auditable meses después.

La solución sigue una **dirección de dependencias en capas** estricta — `Api → Infrastructure → Application → Domain` — donde `Domain` no depende de nada y `Application` depende solo de abstracciones (`IRepository<T>`), nunca directamente de EF Core. Esto mantiene el núcleo de matching y normalización testeable y libre de preocupaciones de infraestructura.

### 🎯 Objetivos del Sistema

| Objetivo | Descripción |
|-----------|-------------|
| 📥 **Ingesta multi-formato** | Parsea CSV, OFX, MT940, ERP JSON y XML de NF-e en una forma canónica única vía `ISourceImporter` |
| Importaciones idempotentes | Las huellas SHA-256 omiten filas iguales en reimportaciones secuenciales; la carrera de escritura concurrente sigue registrada como M5. |
| 🎯 **Matching determinístico** | La comparación por clave exacta (documento de referencia, o monto + fecha dentro de tolerancia) se ejecuta primero y de forma económica |
| 🧮 **Matching difuso (fuzzy)** | Puntaje ponderado que combina similitud de descripción (60%), proximidad de monto (25%) y proximidad de fecha (15%) |
| ⚖️ **Flujo de divergencias** | Las transacciones sin coincidencia se convierten en registros `Divergence` con una razón tipada, asignables y auditables |
| 🏢 **Aislamiento multi-empresa** | Filtrado por `CompanyId` aplicado en la capa de acceso a datos vía filtros globales de consulta de EF Core |
| 💱 **FX multi-moneda y auditable** | La conversión usa la tasa de cambio almacenada para la fecha propia de la transacción, nunca la tasa de hoy |
| 🔐 **Auth JWT con rotación** | Tokens de acceso + refresh, rotación de refresh, y revocación completa de sesión ante la reutilización de un token revocado |
| Historial de auditoria verificable | Las acciones relevantes registran un AuditEvent; las copias archivadas se verifican por hash. |
| ⏱️ **Importaciones asíncronas y resistentes a caídas** | Los archivos enviados por la ruta de importaci?n as?ncrona se encolan como filas `ImportJob` reclamadas con `FOR UPDATE SKIP LOCKED`, seguras ante reinicios |

---

</details>

## 🏗️ Arquitectura del Sistema

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Diagrama de Módulos

```mermaid
flowchart TB
    subgraph API["🌐  CAPA API — MSRFinancialEngine.Api"]
        direction LR
        CTRL["Controllers\n─────────────\nAuth · Transactions · Import\nMatchingRules · Divergences\nReports · Users · Companies"]
        MW["Middleware\n─────────────\nRequestContext\nExceptionHandling\nCompanyContext"]
    end

    subgraph APP["⚙️  CAPA APPLICATION — MSRFinancialEngine.Application"]
        direction TB
        IMPORT["📥 Import\nISourceImporter\nCsv · Ofx · Mt940\nErpJson · NfeXml"]
        MATCH["🎯 Matching\nMatchingEngine\nDeterministic + Fuzzy\nStrategies"]
        WF["✅ Workflow\nApprovalWorkflowService\nDecisiones basadas en rol"]
        AUDIT["📝 Audit & Reports\nAuditService\nReportService"]
        CUR["💱 Currency\nCurrencyConversionService"]
    end

    subgraph DOM["🧬  CAPA DOMAIN — MSRFinancialEngine.Domain"]
        ENT["Entities & Enums\n─────────────────\nCanonicalTransaction\nMatchCandidate · Divergence\nApplicationUser · Company"]
    end

    subgraph INFRA["🗄️  CAPA INFRASTRUCTURE — MSRFinancialEngine.Infrastructure"]
        direction LR
        EF["EfRepository\nFinancialEngineDbContext\nFiltros globales de consulta"]
        WORK["Background Workers\nImportJobWorker\nRetentionWorker"]
        AUTHI["Auth\nJwtTokenIssuer\nDatabaseSeeder"]
    end

    subgraph EXT["🐘  EXTERNO"]
        PG[("PostgreSQL 16\nadvisory locks\nFOR UPDATE SKIP LOCKED")]
        FS[("Sistema de archivos\nArchivo de auditoría JSONL\nStaging de importación")]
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

### Capas de Arquitectura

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
        D1["Entities · Enums\nSin dependencias"]
    end

    L1 --> L2 --> L3 --> L4

    style L1 fill:#1565C0,color:#fff
    style L2 fill:#2E7D32,color:#fff
    style L3 fill:#6A1B9A,color:#fff
    style L4 fill:#BF360C,color:#fff
```

---

</details>

## 🛠️ Stack Tecnológico

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

<table>
<thead>
<tr>
<th>Capa</th>
<th>Tecnología</th>
<th>Versión</th>
<th>Propósito</th>
</tr>
</thead>
<tbody>
<tr>
<td rowspan="2"><strong>🧠 Lenguaje / Runtime</strong></td>
<td>C# / .NET</td>
<td>net8.0</td>
<td>Framework objetivo en los cinco proyectos</td>
</tr>
<tr>
<td>Nullable + ImplicitUsings</td>
<td>enabled</td>
<td>Habilitado en toda la solución, en cada <code>.csproj</code></td>
</tr>
<tr>
<td rowspan="2"><strong>🌐 Web</strong></td>
<td>ASP.NET Core Web API</td>
<td>net8.0</td>
<td>API REST basada en controllers, hospedada en <code>MSRFinancialEngine.Api</code></td>
</tr>
<tr>
<td>Swashbuckle.AspNetCore</td>
<td>6.7.3</td>
<td>UI de OpenAPI/Swagger con esquema de seguridad de token bearer</td>
</tr>
<tr>
<td rowspan="4"><strong>🗄️ Persistencia</strong></td>
<td>PostgreSQL</td>
<td>16-alpine (Docker)</td>
<td>Almacén relacional principal</td>
</tr>
<tr>
<td>Npgsql.EntityFrameworkCore.PostgreSQL</td>
<td>8.0.10</td>
<td>Proveedor de EF Core para PostgreSQL</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore</td>
<td>8.0.10</td>
<td>ORM, migraciones, filtros globales de consulta</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore.Design</td>
<td>8.0.10</td>
<td>Herramientas de migración (<code>dotnet ef</code>)</td>
</tr>
<tr>
<td rowspan="2"><strong>🔐 Auth</strong></td>
<td>Microsoft.AspNetCore.Authentication.JwtBearer</td>
<td>8.0.10</td>
<td>Middleware de autenticación por token bearer</td>
</tr>
<tr>
<td>System.IdentityModel.Tokens.Jwt</td>
<td>8.1.2</td>
<td>Emisión de tokens (<code>JwtTokenIssuer</code>) y validación</td>
</tr>
<tr>
<td rowspan="2"><strong>🚦 Resiliencia</strong></td>
<td>System.Threading.RateLimiting</td>
<td>net8.0 built-in</td>
<td>Limitador de tasa de ventana fija en el endpoint de login</td>
</tr>
<tr>
<td>Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore</td>
<td>8.0.10</td>
<td>Endpoint <code>/health</code>, verifica conectividad con la BD</td>
</tr>
<tr>
<td rowspan="2"><strong>📊 Observabilidad</strong></td>
<td>System.Diagnostics.Metrics (<code>Meter</code>)</td>
<td>net8.0 built-in</td>
<td><code>EngineMetrics</code> — contadores agnósticos de proveedor, sin dependencia de exportador OTel</td>
</tr>
<tr>
<td>X-Correlation-Id</td>
<td>custom</td>
<td>Trazabilidad de extremo a extremo vía <code>RequestContextMiddleware</code></td>
</tr>
<tr>
<td rowspan="3"><strong>🧪 Testing</strong></td>
<td>xunit</td>
<td>2.5.3</td>
<td>Framework de pruebas unitarias e integración</td>
</tr>
<tr>
<td>Microsoft.AspNetCore.Mvc.Testing</td>
<td>8.0.10</td>
<td><code>WebApplicationFactory</code> en memoria para pruebas de API</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore.InMemory</td>
<td>8.0.10</td>
<td>Proveedor en memoria para pruebas unitarias rápidas</td>
</tr>
<tr>
<td rowspan="2"><strong>📦 Despliegue</strong></td>
<td>Docker / Dockerfile</td>
<td>—</td>
<td><code>src/MSRFinancialEngine.Api/Dockerfile</code>, build multi-stage</td>
</tr>
<tr>
<td>docker-compose</td>
<td>—</td>
<td><code>docker-compose.yml</code> — Postgres 16 + API, levantamiento con un solo comando</td>
</tr>
</tbody>
</table>

---

</details>

## 🎨 Patrones de Diseño Aplicados

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| Patrón | Dónde | Justificación |
|---------|-------|-----------|
| 🧩 **Strategy** | `ISourceImporter` (`CsvBankStatementImporter`, `OfxBankStatementImporter`, `Mt940BankStatementImporter`, `ErpJsonImporter`, `NfeXmlImporter`) | Nuevos formatos de importación se conectan sin tocar el núcleo de normalización o matching |
| 🧩 **Strategy** | `IMatchingStrategy` (`DeterministicMatchingStrategy`, `FuzzyMatchingStrategy`) | Los algoritmos de matching son intercambiables y testeables de forma independiente |
| 🏭 **Factory** | `SourceImporterFactory` | Resuelve el `ISourceImporter` correcto a partir de un valor del enum `SourceType` |
| 📚 **Repository** | `IRepository<T>` / `EfRepository<T>` | La capa Application nunca referencia `DbContext` directamente, manteniéndola agnóstica de EF |
| 🧱 **Layered / Clean Architecture** | Estructura de la solución `Api → Infrastructure → Application → Domain` | Las dependencias apuntan solo hacia adentro; `Domain` no tiene referencias |
| 🚦 **Pipeline de Middleware** | `RequestContextMiddleware`, `ExceptionHandlingMiddleware`, `CompanyContextMiddleware` | Preocupaciones transversales (correlation id, forma de error, scoping de tenant) compuestas declarativamente |
| 🔎 **Global Query Filter (multi-tenancy)** | `FinancialEngineDbContext` + `EntityConfigurations` | Aislamiento por empresa aplicado una sola vez, de forma centralizada, en lugar de disciplina por consulta |
| 🗃️ **Unit of Work (implícito)** | `FinancialEngineDbContext.SaveChangesAsync` por alcance de request | Cada request HTTP confirma una única transacción consistente |
| Idempotent Consumer | Huella SHA-256 de la transaccion comprobada antes de insertar | Las reimportaciones secuenciales omiten filas conocidas; los duplicados concurrentes siguen como carrera M5. |
| 🏗️ **Background Worker (Competing Consumers)** | `ImportJobWorker`, `RetentionWorker` con `FOR UPDATE SKIP LOCKED` | Múltiples instancias de la API pueden procesar la misma cola de jobs sin procesamiento duplicado |
| 🛡️ **Guard Clause** | Verificaciones de rol/empresa en todo `ApprovalWorkflowService`, controllers | Los fallos de autorización devuelven 403 explícitos en lugar de degradarse silenciosamente |

---

</details>

## 📁 Estructura del Proyecto

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

```
MSRFinancialEngine/
│
├── 📄 MSRFinancialEngine.slnx           # Archivo de solución (5 proyectos)
├── 📄 NuGet.Config                      # Configuración de fuentes de paquetes
├── 📄 docker-compose.yml                # Postgres 16 + API, levantamiento con un solo comando
├── 📄 .gitignore
├── 📂 .github/workflows/
│   └── 📄 ci.yml                        # Pipeline de CI
│
├── 📂 docs/
│   └── 📄 architecture.md               # Notas de diseño originales (PT-BR), mapa de módulos, modelo de datos, roadmap
│
├── 📂 src/
│   ├── 📂 MSRFinancialEngine.Domain/           # Entidades y enums, cero dependencias
│   │   ├── 📂 Entities/                        # 14 clases de entidad (Company, CanonicalTransaction, ...)
│   │   ├── 📄 Enums.cs                         # SourceType, MatchingRuleType, UserRole, ...
│   │   └── 📄 MSRFinancialEngine.Domain.csproj
│   │
│   ├── 📂 MSRFinancialEngine.Application/      # Casos de uso, sin referencia a EF Core
│   │   ├── 📂 Abstractions/                    # ICompanyContext, IRepository, PagedResult
│   │   ├── 📂 Audit/                           # AuditService, AuditArchiveService
│   │   ├── 📂 Auth/                            # AuthService, IPasswordHasher, Pbkdf2PasswordHasher
│   │   ├── 📂 Currency/                        # CurrencyConversionService
│   │   ├── 📂 Import/                          # 5 implementaciones de ISourceImporter + ImportService/ImportJobService
│   │   ├── 📂 Matching/                        # MatchingEngine, 2 implementaciones de IMatchingStrategy
│   │   ├── 📂 Observability/                   # EngineMetrics (System.Diagnostics.Metrics)
│   │   ├── 📂 Reports/                         # ReportService, ReportModels
│   │   ├── 📂 Retention/                       # RetentionService
│   │   └── 📂 Workflow/                        # ApprovalWorkflowService
│   │
│   ├── 📂 MSRFinancialEngine.Infrastructure/   # EF Core, workers, JWT, wiring de DI
│   │   ├── 📂 Audit/                           # FileSystemAuditArchiveStore
│   │   ├── 📂 Auth/                            # DatabaseSeeder, JwtTokenIssuer, JwtOptions
│   │   ├── 📂 Import/                          # ImportJobWorker, PostgresImportJobClaimer
│   │   ├── 📂 Persistence/                     # FinancialEngineDbContext, EfRepository, 8 migraciones
│   │   ├── 📂 Retention/                       # RetentionWorker
│   │   └── 📄 DependencyInjection.cs           # AddFinancialEngineInfrastructure()
│   │
│   └── 📂 MSRFinancialEngine.Api/              # Host de ASP.NET Core
│       ├── 📂 Controllers/                     # 12 controllers (Auth, Transactions, Import, ...)
│       ├── 📂 Middleware/                      # RequestContext, ExceptionHandling, CompanyContext
│       ├── 📄 Program.cs                       # Wiring de DI, configuración JWT, migración al iniciar, seeding
│       ├── 📄 Dockerfile                       # Build multi-stage
│       ├── 📄 appsettings.json / .Development.json
│       └── 📄 MSRFinancialEngine.Api.http      # Colección manual de requests HTTP
│
├── 📂 tests/
│   └── 📂 MSRFinancialEngine.Tests/            # 38 archivos fuente C# de prueba (xUnit)
│       ├── 📂 Api/                             # Pruebas de integración vía ApiTestFactory
│       ├── 📂 Audit/, Currency/, Import/, Matching/, MultiCompany/, Reports/, Retention/, Workflow/
│
├── 📄 README.md                          # 🇺🇸 English (principal)
├── 📄 README_PT.md                       # 🇧🇷 Português
└── 📄 README_ES.md                       # 🇪🇸 Español
```

---

</details>

## 📦 Módulos del Sistema

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### 🧬 Domain — Entidades & Enums

El proyecto `MSRFinancialEngine.Domain` no tiene referencias a otros proyectos. Define el vocabulario que hablan todas las demás capas.

| Grupo | Miembros |
|-------|---------|
| Entidades financieras | `Company`, `Source`, `RawTransaction`, `CanonicalTransaction`, `ExchangeRate` |
| Entidades de matching | `MatchingRule`, `MatchCandidate`, `Divergence`, `ApprovalDecision` |
| Entidades de identidad | `ApplicationUser`, `RefreshToken` |
| Entidades operativas | `ImportJob`, `AuditEvent`, `AuditArchive` |
| Enums | `SourceType`, `MatchingRuleType`, `MatchCandidateStatus`, `DivergenceReason`, `DivergenceStatus`, `ApprovalDecisionType`, `UserRole` |

---

### 📥 Import — Ingesta de Fuentes

`ISourceImporter` se implementa una vez por cada formato externo; `SourceImporterFactory` resuelve el correcto a partir del `SourceType` de una fuente.

| Importador | `SourceType` | Formato | Ejemplo de configuración |
|----------|--------------|--------|-----------------|
| `CsvBankStatementImporter` | `BankStatementCsv` (0) | Extracto bancario CSV | `{"delimiter":",","dateFormat":"yyyy-MM-dd","hasHeader":true,"defaultCurrency":"BRL"}` |
| `OfxBankStatementImporter` | `BankStatementOfx` (1) | Extracto bancario OFX | `{"defaultCurrency":"BRL"}` |
| `ErpJsonImporter` | `ErpJson` (2) | Exportación de ERP en JSON | `{}` |
| `NfeXmlImporter` | `InvoiceXmlNfe` (3) | Factura electrónica brasileña en XML (NF-e) | `{"defaultCurrency":"BRL"}` |
| `Mt940BankStatementImporter` | `BankStatementMt940` (4) | Extracto bancario SWIFT MT940 | `{"defaultCurrency":"BRL"}` |

`ImportService` orquesta las importaciones síncronas; `ImportJobService` e `IImportJobClaimer` (`PostgresImportJobClaimer`) impulsan el camino asíncrono. `ReprocessService` maneja la invalidación de fuentes y la reimportación. Cada registro crudo producido es un `RawImportedTransaction` intermedio, hasheado para idempotencia antes de convertirse en una `CanonicalTransaction`.

---

### 🎯 Matching Engine

`MatchingEngine` ejecuta las implementaciones de `IMatchingStrategy` en el orden de `MatchingRule.Priority` dentro de un `MatchingContext`.

| Estrategia | Clase | Lógica |
|----------|-------|-------|
| Determinística | `DeterministicMatchingStrategy` | Coincidencia exacta de `ReferenceDoc` puntúa 1.0; monto + fecha dentro de tolerancia puntúa 0.95 |
| Difusa (Fuzzy) | `FuzzyMatchingStrategy` | Mezcla ponderada: similitud de descripción 60% (`StringSimilarity`), proximidad de monto 25%, proximidad de fecha 15% |

Clases de apoyo: `AmountComparer` (tolerancia y manejo de `matchOppositeSigns`), `DivergenceReasonAnalyzer` (asigna un `DivergenceReason` cuando nada coincide), `IMatchingRunGuard` / `PostgresMatchingRunGuard` (advisory lock de PostgreSQL que asegura una sola corrida de matching por empresa a la vez — una segunda llamada concurrente recibe **409**).

Los pares con puntaje ≥ 0.98 se auto-aprueban (`MatchCandidateStatus.AutoApproved`); el resto se convierte en candidatos `PendingReview`; las transacciones sin ningún candidato se convierten en una `Divergence`.

---

### ✅ Workflow — Aprobación & Decisiones

`ApprovalWorkflowService` (`IApprovalWorkflowService`) implementa el lado humano-en-el-ciclo de la reconciliación.

| Capacidad | Detalle |
|-----------|--------|
| Asignación | Una `Divergence` se asigna a un usuario específico para revisión |
| Tipos de decisión | `AcceptSuggestion`, `ManualMatch`, `MarkNotReconcilable` (`ApprovalDecisionType`) |
| Autorización | La decisión siempre se atribuye al llamante autenticado; `userId` nunca se acepta en el cuerpo de la petición |
| Límite de aprobación | El rol `Approver` está limitado por `ApprovalLimitAmount` (null = ilimitado); los intentos fuera de límite devuelven 403 |

---

### 📝 Audit & Reports

| Servicio | Responsabilidad |
|---------|----------------|
| `AuditService` | Registra un evento de auditoria por importacion, coincidencia, asignacion y decision; las copias archivadas llevan hash SHA-256. |
| `AuditArchiveService` | Copia un rango de fechas de eventos de auditoría a un archivo JSON Lines (`FileSystemAuditArchiveStore`), registra un hash SHA-256, marca cada evento como `ArchivedAtUtc` |
| `ReportService` | Tasa de reconciliación, antigüedad de divergencias, historial de decisiones por usuario, exportación de auditoría |

El archivado es por evento, no por ventana: un evento que llega tarde dentro de un período ya archivado se captura en la siguiente pasada en lugar de omitirse silenciosamente.

---

### 💱 Currency & Retention

`CurrencyConversionService` (`ICurrencyConversionService`) convierte usando el `ExchangeRate` almacenado para la fecha propia de la transacción — nunca la tasa de hoy — de modo que una reconciliación siga siendo reproducible. El matching cruzado de monedas (`crossCurrency: true` en una regla) convierte ambos lados a la moneda base de la empresa antes de comparar; una transacción en moneda extranjera sin tasa para su fecha se convierte en una `Divergence` con razón `CurrencyMismatch` en lugar de coincidir a ciegas.

`RetentionService` / `RetentionWorker` purgan únicamente refresh tokens revocados/expirados y jobs de importación finalizados, en un horizonte configurable (`RefreshTokenDays`, `ImportJobDays`). `AuditEventDays: 0` es el valor por defecto y deshabilita por completo la purga de auditoría, ya que la evidencia de cumplimiento nunca debería desaparecer sin una política de negocio explícita.

---

### 🗄️ Infrastructure — Persistencia & Auth

| Componente | Rol |
|-----------|------|
| `FinancialEngineDbContext` | Contexto de EF Core; los filtros globales de consulta aplican el aislamiento por `CompanyId` automáticamente cuando `ICompanyContext` porta un tenant |
| `EfRepository<T>` | Implementación genérica de `IRepository<T>`, el único lugar donde la capa Application toca EF Core indirectamente |
| `EntityConfigurations` | Mapeos Fluent API para todas las entidades |
| Migraciones (8) | `InitialCreate` → `FixTransactionDateColumnType` → `AddUserRolesAndApprovalLimits` → `AddUserPasswordHash` → `AddRefreshTokensAndLoginLockout` → `AddImportJobs` → `AddAuditArchives` → `AddAuditEventArchivedMark` |
| `JwtTokenIssuer` | Emite tokens de acceso (60 min) y refresh (7 días) |
| `Pbkdf2PasswordHasher` | Hashing de contraseñas basado en PBKDF2 (`IPasswordHasher`) |
| `DatabaseSeeder` | Crea el primer usuario `Admin` al iniciar con la base de datos vacía, a partir de la configuración `SeedAdmin` |
| `DependencyInjection.cs` | `AddFinancialEngineInfrastructure()` — método único de extensión de composition-root |

---

### 🌐 Api — Controllers & Middleware

12 controllers bajo `api/[controller]`: `Auth`, `Companies`, `Divergences`, `ExchangeRates`, `Import`, `MatchCandidates`, `MatchingRules`, `Reports`, `Sources`, `Transactions`, `Users`, más endpoints de corridas de matching en `Transactions`/`Divergences`. Orden del pipeline en `Program.cs`: redirección HTTPS → `RequestContextMiddleware` (correlation id) → `ExceptionHandlingMiddleware` → rate limiter → autenticación → `CompanyContextMiddleware` (resolución de tenant) → autorización → controllers → `/health`.

---

</details>

## 💼 Reglas de Negocio

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### 🔐 Reglas de Autenticación & Sesión

| # | Regla | Aplicación |
|---|------|-------------|
| RN-01 | Todo endpoint requiere un token bearer excepto `POST /api/auth/login` y `GET /health` | `[Authorize]` por defecto vía `AddAuthorization()` |
| RN-02 | Una cuenta se bloquea tras `MaxFailedLoginAttempts` (por defecto 5) fallos consecutivos | `AuthService`, `LockoutMinutes` (por defecto 15) |
| RN-03 | El login además está limitado por tasa según la IP de origen (por defecto 10/min) | Política de ventana fija de `AddRateLimiter`, devuelve 429 |
| RN-04 | Un login exitoso reinicia el contador de fallos | `AuthService.Login` |
| RN-05 | Los refresh tokens se rotan: cada renovación revoca el token recién usado | `AuthService.Refresh` |
| RN-06 | Reutilizar un refresh token ya revocado revoca **todas** las sesiones de ese usuario | `AuthService.Refresh` — respuesta de detección de fuga |
| RN-07 | Un admin recién sembrado se marca con `mustChangePassword: true` | `DatabaseSeeder` |

### 🏢 Reglas de Multi-Tenancy

| # | Regla | Aplicación |
|---|------|-------------|
| RN-08 | La empresa activa siempre proviene del claim del JWT, nunca de un parámetro del cliente | `CompanyContextMiddleware` |
| RN-09 | El header de override `X-Company-Id` solo se respeta para usuarios `Admin` sin empresa fija | `CompanyContextMiddleware` |
| RN-10 | Sin un contexto de empresa resuelto, no se aplica ningún filtro de tenant (jobs internos, operaciones de admin) | Filtro global de consulta de `FinancialEngineDbContext` |
| RN-11 | Las consultas deliberadas entre empresas requieren `IgnoreQueryFilters()` explícito | `FinancialEngineDbContext` |

### 📥 Reglas de Importación

| # | Regla | Aplicación |
|---|------|-------------|
| RN-12 | Reimportar un registro idéntico es un no-op, detectado por hash SHA-256 | Hashing de `ImportService` / `RawImportedTransaction` |
| RN-13 | Un `Source` inactivo (`active: false`) rechaza nuevas importaciones, síncronas o asíncronas | `ImportService`, `ImportJobService` |
| RN-14 | Invalidar una fuente elimina solo sus transacciones **no reconciliadas** y sus divergencias | `ReprocessService` |
| RN-15 | Los jobs de importación asíncrona atascados en `Running` más allá de `StaleJobMinutes` se reencolan al iniciar | `ImportJobWorker` |
| RN-16 | La reclamación de jobs usa `FOR UPDATE SKIP LOCKED` para que ninguna instancia procese el mismo job dos veces | `PostgresImportJobClaimer` |

### 🎯 Reglas de Matching & Aprobación

| # | Regla | Aplicación |
|---|------|-------------|
| RN-17 | Una corrida de matching es exclusiva por empresa; una segunda corrida concurrente devuelve 409 | `PostgresMatchingRunGuard` — advisory lock de PostgreSQL |
| RN-18 | Los pares con puntaje ≥ 0.98 se auto-aprueban; el resto queda como candidatos pendientes | `MatchingEngine` |
| RN-19 | Una transacción en moneda extranjera sin tasa de cambio para su fecha nunca se concilia a ciegas | `CurrencyConversionService` → `DivergenceReason.CurrencyMismatch` |
| RN-20 | Una decisión siempre se atribuye al llamante autenticado, no a un parámetro del cuerpo | `ApprovalWorkflowService`, `DivergencesController` |
| RN-21 | Un `Approver` no puede decidir más allá de su `ApprovalLimitAmount` | `ApprovalWorkflowService` — devuelve 403 con la razón |
| RN-22 | Desactivar un usuario revoca sus sesiones activas de inmediato | `UsersController` / `AuthService` |
| RN-23 | Un `Admin` no puede desactivarse a sí mismo | `UsersController` |

---

</details>

## ✅ Requisitos Funcionales

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| ID | Requisito | Prioridad | Estado |
|----|-------------|----------|--------|
| **RF-01** | El sistema deberá autenticar usuarios vía `POST /api/auth/login` y emitir tokens de acceso + refresh | 🔴 Alta | ✅ Implementado |
| **RF-02** | El sistema deberá rotar los refresh tokens en cada `POST /api/auth/refresh` | 🔴 Alta | ✅ Implementado |
| **RF-03** | El sistema deberá permitir que un usuario cambie su propia contraseña y termine otras sesiones | 🟡 Media | ✅ Implementado |
| **RF-04** | El sistema deberá importar extractos bancarios en formatos CSV, OFX y MT940 | 🔴 Alta | ✅ Implementado |
| **RF-05** | El sistema deberá importar datos de ERP en formato JSON | 🔴 Alta | ✅ Implementado |
| **RF-06** | El sistema deberá importar facturas electrónicas brasileñas (NF-e) en formato XML | 🟡 Media | ✅ Implementado |
| **RF-07** | El sistema deberá rechazar importaciones duplicadas mediante hashing de contenido | 🔴 Alta | ✅ Implementado |
| **RF-08** | El sistema debera admitir jobs de importacion asincrona para archivos enviados y devolver 202 | Media | Implementado |
| **RF-09** | El sistema deberá exponer el estado del job de importación vía `GET /api/import/jobs/{id}` | 🟡 Media | ✅ Implementado |
| **RF-10** | El sistema deberá ejecutar el matching determinístico antes del matching difuso | 🔴 Alta | ✅ Implementado |
| **RF-11** | El sistema deberá calcular un puntaje de matching difuso a partir de descripción, monto y fecha | 🔴 Alta | ✅ Implementado |
| **RF-12** | El sistema deberá auto-aprobar candidatos de coincidencia con puntaje ≥ 0.98 | 🟡 Media | ✅ Implementado |
| **RF-13** | El sistema deberá crear una `Divergence` para cualquier transacción sin coincidencia | 🔴 Alta | ✅ Implementado |
| **RF-14** | El sistema deberá permitir asignar una divergencia a un usuario específico | 🔴 Alta | ✅ Implementado |
| **RF-15** | El sistema deberá permitir decidir una divergencia (aceptar / coincidencia manual / no reconciliable) | 🔴 Alta | ✅ Implementado |
| **RF-16** | El sistema deberá aplicar límites de aprobación por rol | 🟡 Media | ✅ Implementado |
| **RF-17** | El sistema deberá soportar matching entre monedas usando tasas de cambio almacenadas | 🟡 Media | ✅ Implementado |
| **RF-18** | El sistema deberá aislar todas las consultas por empresa vía el tenant derivado del JWT | 🔴 Alta | ✅ Implementado |
| **RF-19** | El sistema debera registrar un evento de auditoria por cada accion relevante | Alta | Implementado |
| **RF-20** | El sistema deberá exportar eventos de auditoría para un rango de fechas | 🟡 Media | ✅ Implementado |
| **RF-21** | El sistema deberá archivar eventos de auditoría en un almacén de archivos durable con verificación por hash | 🟡 Media | ✅ Implementado |
| **RF-22** | El sistema deberá soportar archivado programado automático de auditoría | 🟢 Baja | ✅ Implementado |
| **RF-23** | El sistema deberá purgar únicamente refresh tokens revocados/expirados y jobs de importación finalizados | 🟢 Baja | ✅ Implementado |
| **RF-24** | El sistema deberá reportar la tasa de reconciliación automática por empresa | 🟡 Media | ✅ Implementado |
| **RF-25** | El sistema deberá paginar todos los endpoints de listado, con un tope de tamaño de página de 200 | 🟡 Media | ✅ Implementado |

---

</details>

## ⚡ Requisitos No Funcionales

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| ID | Categoría | Requisito | Objetivo |
|----|----------|-------------|--------|
| **RNF-01** | ⚡ Rendimiento | La pasada de matching determinístico es O(n) por regla ordenada por prioridad | lineal por regla, búsquedas indexadas |
| **RNF-02** | 🔐 Seguridad | La clave de firma JWT debe tener al menos 32 bytes; la app se niega a iniciar en caso contrario | aplicado en `Program.cs` al arrancar |
| **RNF-03** | 🔐 Seguridad | Contraseñas hasheadas con PBKDF2, nunca almacenadas en texto plano | `Pbkdf2PasswordHasher` |
| **RNF-04** | 🔐 Seguridad | Endpoint de login limitado por tasa por IP | 10 solicitudes/minuto por defecto |
| **RNF-05** | 🧱 Confiabilidad | Los jobs de importación sobreviven a reinicios de la aplicación | la tabla de jobs es la cola, no la memoria |
| **RNF-06** | 🧱 Confiabilidad | Ningún archivo se procesa dos veces entre instancias | `FOR UPDATE SKIP LOCKED` |
| **RNF-07** | 🧱 Confiabilidad | Las corridas de matching no pueden competir dentro de la misma empresa | advisory lock de PostgreSQL, entre instancias |
| **RNF-08** | 📊 Observabilidad | Toda respuesta lleva `X-Correlation-Id` | `RequestContextMiddleware` |
| **RNF-09** | 📊 Observabilidad | Los contadores principales se exponen vía la API estándar `Meter` de .NET | `EngineMetrics`, agnóstico de exportador |
| **RNF-10** | 🔐 Cumplimiento | Los eventos de auditoría nunca se eliminan silenciosamente; la purga requiere configuración explícita | `AuditEventDays: 0` por defecto |
| **RNF-11** | 🔐 Cumplimiento | Las copias archivadas de auditoría son verificables por hash | SHA-256 por archivo de archivado |
| **RNF-12** | 🌍 Portabilidad | Se ejecuta idénticamente vía `docker compose up` o `dotnet run` local | `docker-compose.yml` + variables de entorno documentadas |
| **RNF-13** | 🧪 Testeabilidad | La capa Application no tiene dependencia directa de EF Core | Abstracción `IRepository<T>` |
| **RNF-14** | 🧪 Testeabilidad | Las pruebas de integración de la API corren contra un `WebApplicationFactory` aislado | `ApiTestFactory` |
| **RNF-15** | 📦 Mantenibilidad | La solución aplica una dirección de dependencias estrictamente hacia adentro | Capas de 4 proyectos, `Domain.csproj` no tiene referencias |
| **RNF-16** | ⚙️ Configurabilidad | Los intervalos de retención y de workers son configurables externamente | secciones `Retention`, `ImportWorker`, `Auth` de `appsettings.json` |

---

</details>

## 🗄️ Modelo de Datos

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Diagrama Entidad-Relación

```mermaid
erDiagram
    COMPANY ||--o{ SOURCE : "posee"
    COMPANY ||--o{ CANONICAL_TRANSACTION : "delimita"
    COMPANY ||--o{ MATCHING_RULE : "configura"
    COMPANY ||--o{ APPLICATION_USER : "emplea"
    SOURCE ||--o{ RAW_TRANSACTION : "produce"
    SOURCE ||--o{ IMPORT_JOB : "encola"
    RAW_TRANSACTION ||--|| CANONICAL_TRANSACTION : "normaliza a"
    CANONICAL_TRANSACTION ||--o{ MATCH_CANDIDATE : "participa en"
    MATCHING_RULE ||--o{ MATCH_CANDIDATE : "genera"
    CANONICAL_TRANSACTION ||--o| DIVERGENCE : "genera"
    DIVERGENCE ||--o{ APPROVAL_DECISION : "resuelto por"
    APPLICATION_USER ||--o{ APPROVAL_DECISION : "toma"
    APPLICATION_USER ||--o{ REFRESH_TOKEN : "posee"
    APPLICATION_USER ||--o{ AUDIT_EVENT : "dispara"
    AUDIT_EVENT }o--o| AUDIT_ARCHIVE : "copiado en"
    EXCHANGE_RATE }o--|| COMPANY : "convierte para"

    COMPANY {
        guid Id
        string Name
        string TaxId
        string BaseCurrencyCode
    }
    SOURCE {
        guid Id
        guid CompanyId
        int Type "enum SourceType"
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
        string Hash "clave de idempotencia SHA-256"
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
        bool ArchivedAtUtc "marcador nullable"
    }
    EXCHANGE_RATE {
        string CurrencyCode
        string BaseCurrencyCode
        date Date
        decimal RateToBase
    }
```

### Modelo de Aislamiento Multi-Tenancy

| Mecanismo | Detalle |
|-----------|--------|
| Fuente del filtro | `ICompanyContext`, poblado por `CompanyContextMiddleware` desde el claim del JWT o un header `X-Company-Id` exclusivo para admin |
| Punto de aplicación | Filtro global de consulta de EF Core en `FinancialEngineDbContext` — se aplica a cada `DbSet` multi-tenant |
| Vía de escape | `IgnoreQueryFilters()`, usado solo por jobs internos y operaciones de admin explícitamente entre empresas |
| Contexto ausente | No se aplica ningún filtro — reservado para workers en background que operan entre empresas |

### Claves de Configuración (`appsettings.json`)

| Sección | Clave | Por defecto | Propósito |
|---------|-----|---------|---------|
| `Jwt` | `SigningKey` / `Issuer` / `Audience` | — (requerido, ≥32 bytes) | Firma y validación de tokens |
| `ConnectionStrings` | `Postgres` | — (requerido por variable de entorno o secret manager) | Conexión a PostgreSQL; no hay contraseña predeterminada en el repositorio |
| `SeedAdmin` | `Email` / `Password` | — | Primer administrador creado con la base de datos vacía |
| `Auth` | `MaxFailedLoginAttempts` / `LockoutMinutes` / `LoginRateLimitPerMinute` | 5 / 15 / 10 | Protección contra fuerza bruta |
| `ImportWorker` | `PollSeconds` / `StaleJobMinutes` | 10 / 30 | Cadencia del worker de importación asíncrona y recuperación de jobs atascados |
| `Retention` | `RefreshTokenDays` / `ImportJobDays` / `AuditEventDays` / `AutoArchiveAudit` / `AuditArchiveLagDays` / `AuditArchivePath` | 30 / 90 / 0 / — / — / — | Política de ciclo de vida de los datos |

---

</details>

## 🔄 Flujos del Sistema

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Flujo de Importación Asíncrona

```mermaid
sequenceDiagram
    autonumber
    participant C as 👤 Cliente
    participant API as 🌐 ImportController
    participant Q as 🗄️ ImportJob (Postgres)
    participant W as ⚙️ ImportJobWorker
    participant P as 📥 ISourceImporter

    C->>API: POST /api/import/{sourceId}/async (archivo)
    API->>Q: INSERT ImportJob (Queued)
    API-->>C: 202 Accepted {id, status: Queued}
    loop cada PollSeconds
        W->>Q: SELECT ... FOR UPDATE SKIP LOCKED
        Q-->>W: job reclamado
        W->>Q: UPDATE status = Running
        W->>P: Parse(archivo)
        P-->>W: RawImportedTransaction[]
        W->>W: Hash + deduplicación + persistir CanonicalTransaction
        W->>Q: UPDATE status = Completed (parsed, imported, duplicates)
    end
    C->>API: GET /api/import/jobs/{id}
    API-->>C: {status: Completed, totalParsed, imported, duplicates}
```

### Flujo de Corrida de Matching

```mermaid
flowchart TD
    START([POST /matching/run/companyId]) --> LOCK{Advisory lock\nlibre para la empresa?}
    LOCK -- No --> C409([409 Conflict])
    LOCK -- Sí --> RULES[Cargar MatchingRule activas\nordenadas por Priority]
    RULES --> DET{Regla\ndeterminística?}
    DET -- Sí --> DETMATCH[Comparación por clave exacta\n/ tolerancia]
    DET -- No --> FUZZY[Estrategia difusa\ndescripción+monto+fecha]
    DETMATCH --> SCORE{Score >= 0.98?}
    FUZZY --> SCORE
    SCORE -- Sí --> AUTO[MatchCandidate\nAutoApproved]
    SCORE -- Parcial --> PENDING[MatchCandidate\nPendingReview]
    SCORE -- Sin coincidencia --> DIVERGE[Divergence creada\ncon Reason]
    AUTO --> UNLOCK
    PENDING --> UNLOCK
    DIVERGE --> UNLOCK[Liberar advisory lock]
    UNLOCK --> DONE([Resumen de corrida devuelto])

    style START fill:#1565C0,color:#fff
    style DONE fill:#2E7D32,color:#fff
    style C409 fill:#B71C1C,color:#fff
    style DIVERGE fill:#BF360C,color:#fff
```

### Flujo de Rotación de Refresh Token

```mermaid
sequenceDiagram
    autonumber
    participant U as 👤 Usuario
    participant A as 🔐 AuthController
    participant S as ⚙️ AuthService
    participant DB as 🗄️ Tabla RefreshToken

    U->>A: POST /auth/refresh {refreshToken}
    A->>S: Refresh(refreshToken)
    S->>DB: Buscar token
    alt Token ya revocado
        S->>DB: Revocar TODOS los tokens del usuario
        S-->>A: 401 — sesión comprometida
    else Token válido y activo
        S->>DB: Revocar este token
        S->>DB: Insertar nuevo refresh token
        S-->>A: {accessToken, refreshToken}
    end
    A-->>U: Respuesta
```

### Máquina de Estados de Decisión de Divergencia

```mermaid
stateDiagram-v2
    [*] --> Open: Divergencia creada
    Open --> InReview: Asignada a un usuario
    InReview --> Resolved: AcceptSuggestion / ManualMatch
    InReview --> NotReconcilable: MarkNotReconcilable
    InReview --> Open: Desasignada / reiniciada
    Resolved --> [*]
    NotReconcilable --> [*]
```

### Flujo de Archivado de Auditoría

```mermaid
flowchart LR
    TICK([Tick diario del worker]) --> WINDOW[Calcular ventana\nnow - AuditArchiveLagDays]
    WINDOW --> COPY[Copiar filas de AuditEvent\na archivo JSON Lines]
    COPY --> HASH[Calcular SHA-256\ndel contenido del archivo]
    HASH --> MARK[Marcar cada evento\ncomo ArchivedAtUtc]
    MARK --> PURGE{AuditEventDays > 0?}
    PURGE -- Sí --> DELETE[Eliminar eventos archivados\nmás antiguos que el horizonte]
    PURGE -- No --> KEEP[Mantener todos los eventos\npolítica por defecto]

    style TICK fill:#1565C0,color:#fff
    style DELETE fill:#BF360C,color:#fff
    style KEEP fill:#2E7D32,color:#fff
```

---

</details>

## 🔐 Seguridad

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Controles Implementados

| Control | Implementación | Efecto |
|---------|---------------|--------|
| 🔐 **Autenticación JWT Bearer** | `AddJwtBearer` con validación completa (issuer, audience, lifetime, clave de firma) | Todo endpoint no público requiere un token válido y no vencido |
| 🚫 **Clave de firma fuerte obligatoria** | `Program.cs` lanza una excepción al iniciar si `Jwt:SigningKey` falta o tiene menos de 32 bytes | Elimina por construcción los despliegues con secretos débiles |
| 🔁 **Rotación de refresh token con detección de fuga** | `AuthService.Refresh` | Reutilizar un token revocado elimina todas las sesiones de ese usuario |
| 🚦 **Limitación de tasa en el login** | Limitador de ventana fija indexado por IP remota, 429 en exceso | Ralentiza ataques de credential-stuffing y enumeración de correos |
| 🔒 **Bloqueo de cuenta** | `MaxFailedLoginAttempts` / `LockoutMinutes` | Detiene ataques de fuerza bruta dirigidos a una sola cuenta |
| 🏢 **Aislamiento de tenant por construcción** | Filtro global de consulta de EF Core indexado por `CompanyId` derivado del JWT | Los usuarios no-admin no cruzan empresas; el override `X-Company-Id` es exclusivo de admin |
| 🧾 **Decisiones atribuidas por el servidor** | `userId` nunca se acepta desde el cuerpo de la petición para decisiones de aprobación | Evita la suplantación en el registro de auditoría |
| 🔑 **Hashing de contraseñas con PBKDF2** | `Pbkdf2PasswordHasher` | Ninguna contraseña en texto plano o cifrada de forma reversible en reposo |
| `AuditService` | Registra un evento de auditoria por importacion, coincidencia, asignacion y decision; las copias archivadas llevan hash SHA-256. |
| 🌐 **Redirección HTTPS** | `app.UseHttpsRedirection()` | Desalienta el transporte en texto plano en entornos que no son de desarrollo |

### Limitaciones de Seguridad Conocidas

> [!WARNING]
> Estas son brechas actuales y honestas. Revíselas antes de exponer la API más allá de una red interna confiable.

| Limitación | Riesgo | Vía de mitigación |
|------------|------|-----------------|
| 🔓 **JWT no tiene lista de revocación incorporada** | Un token de acceso robado sigue siendo válido hasta su vencimiento de 60 minutos | Introducir un token de corta duración + una lista de denegación del lado del servidor, o reducir el tiempo de vida del token |
| 🐘 **Los advisory locks tienen alcance de sesión** | Una caída abrupta de conexión a mitad de una corrida podría, en casos raros, dejar una corrida bloqueada aparentemente por un momento | Combinar con un timeout de lock / verificación de heartbeat |
| 🧪 **El proveedor `InMemory` de EF se usa en pruebas** | Algunos comportamientos específicos de PostgreSQL (advisory locks, `FOR UPDATE SKIP LOCKED`) no se ejercitan en todas las pruebas en memoria | Complementar con una suite de pruebas de Postgres basada en contenedores para esos caminos |
| Secretos locales | Compose exige valores privados de `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY` y `SEED_ADMIN_PASSWORD`; el repositorio no define contrasenas predeterminadas. | Mantenga `.env` privado y use valores unicos en despliegues. |
| 📄 **Los campos `ConfigJson` son cadenas de forma libre** | Un JSON malformado en `Source.ConfigJson` o `MatchingRule.ConfigJson` falla al parsear, no al guardar | Agregar validación de esquema al escribir, por `SourceType`/`MatchingRuleType` |
| Limites de carga | La API no define limites propios por archivo/cuerpo; las importaciones asincronas copian archivos a staging y solo los limites del host/proxy pueden permitir consumo excesivo de memoria o disco (M2). | Aplicar limites en la app antes de parsear/copiar y responder 413. |
| Escrituras financieras concurrentes | La deduplicacion por hash y las decisiones de divergencia pueden competir si solicitudes concurrentes superan las lecturas iniciales (M5). | Agregar unicidad (CompanyId, Hash) y transiciones condicionales en una transaccion. |
| 🗂️ **Los archivos de auditoría archivados viven en la ruta de sistema de archivos configurada** | Un volumen de contenedor efímero para `Retention:AuditArchivePath` no archiva nada de forma durable | El documento ya advierte sobre esto; aplicar con una verificación al inicio contra un montaje durable |
| 🔍 **Sin cifrado a nivel de campo para PII en `ApplicationUser`** | El email y el nombre se almacenan en texto claro en la base de datos | Aceptable para el alcance actual; agregar cifrado a nivel de columna si el alcance regulatorio se amplía |

---

</details>

## 🚀 Instalación & Ejecución

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Prerrequisitos

```bash
# .NET 8 SDK
dotnet --version        # se espera 8.x

# Docker + Docker Compose (para el camino en contenedores)
docker --version
docker compose version
```

### Compilación

```bash
# Restaurar y compilar toda la solución
dotnet build MSRFinancialEngine.slnx

# Compilar un solo proyecto
dotnet build src/MSRFinancialEngine.Api/MSRFinancialEngine.Api.csproj
```

### Ejecución

**Opción 1 — todo en contenedores**

```bash
# Copie .env.example a .env y defina valores únicos para las tres variables requeridas.
cp .env.example .env
docker compose up --build
# API:     http://localhost:8080
# Swagger: http://localhost:8080/swagger
```

**Opción 2 — Postgres en contenedor, API local**

```bash
# Copie .env.example a .env, defina sus tres secretos y use la contraseña configurada en PostgreSQL.
cp .env.example .env
docker compose up -d postgres

# Defina valores únicos para esta ejecución local.
export ConnectionStrings__Postgres="Host=localhost;Port=5432;Database=msr_financial_engine;Username=msr_user;Password=<POSTGRES_PASSWORD>"
export Jwt__SigningKey="<valor-aleatorio-unico-com-pelo-menos-32-bytes>"
export SEED_ADMIN_PASSWORD="<UNIQUE_STRONG_ADMIN_PASSWORD>"
export SeedAdmin__Password="$SEED_ADMIN_PASSWORD"

dotnet run --project src/MSRFinancialEngine.Api
```

La aplicación se niega a iniciar si `ConnectionStrings__Postgres` no está configurada. No use credenciales de ejemplo en ningún entorno.

Las migraciones se aplican automáticamente al iniciar (`db.Database.Migrate()` en `Program.cs`). En la primera ejecución, si no existe ningún usuario, se siembra un `Admin` a partir de `SeedAdmin:Email` / `SeedAdmin:Password`, marcado con `mustChangePassword: true`.

### Primer Login

```bash
BASE=http://localhost:8080/api

TOKEN=$(curl -s -X POST $BASE/auth/login -H "Content-Type: application/json" \
  -d "{\"email\":\"admin@msrfinancialengine.local\",\"password\":\"$SEED_ADMIN_PASSWORD\"}" | jq -r .accessToken)

curl $BASE/transactions -H "Authorization: Bearer $TOKEN"
```

### Objetivos de Dotnet

| Comando | Propósito |
|---------|---------|
| `dotnet build MSRFinancialEngine.slnx` | Compila todos los proyectos de la solución |
| `dotnet run --project src/MSRFinancialEngine.Api` | Ejecuta la API localmente |
| `dotnet test` | Ejecuta la suite completa de xUnit |
| `dotnet ef migrations add <Name> -p src/MSRFinancialEngine.Infrastructure -s src/MSRFinancialEngine.Api` | Agrega una nueva migración de EF Core |
| `docker compose up --build` | Compila y ejecuta Postgres + API en contenedores |
| `docker compose up -d postgres` | Inicia solo la base de datos |

### Configuración de Compilación

| Configuración | Valor | Declarado en |
|---------|-------|-------------|
| `TargetFramework` | `net8.0` | cada `.csproj` |
| `Nullable` / `ImplicitUsings` | `enable` | cada `.csproj` |
| Imagen Docker (API) | multi-stage, `src/MSRFinancialEngine.Api/Dockerfile` | `docker-compose.yml` |
| Imagen de Postgres | `postgres:16-alpine` | `docker-compose.yml` |
| `ASPNETCORE_URLS` (contenedor) | `http://+:8080` | `docker-compose.yml` |
| `InternalsVisibleTo` | `MSRFinancialEngine.Tests` | `MSRFinancialEngine.Api.csproj` |

---

</details>

## 🧪 Pruebas Automatizadas

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Arquitectura de Pruebas

```mermaid
flowchart TB
    subgraph UNIT["🧪 Pruebas Unitarias"]
        M["Matching/*\nAmountComparer · StringSimilarity\nDeterministic · Fuzzy strategies"]
        IMP["Import/*\nCsv · Ofx · Mt940 · ErpJson · NfeXml"]
        CUR["Currency/*\nCurrencyConversionServiceTests"]
    end
    subgraph INTEG["🔗 Pruebas de Integración"]
        API["Api/*\nApiTestFactory (WebApplicationFactory)\nAuthentication · Sessions · RateLimit"]
        MULTI["MultiCompany/*\nCompanyIsolationTests"]
        WF["Workflow/*\nApprovalWorkflowServiceTests"]
        AUD["Audit/*, Reports/*, Retention/*"]
    end
    subgraph RUNNER["⚙️ Ejecución"]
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

### Resumen de la Suite de Pruebas

| Directorio | Enfoque | Archivos de ejemplo |
|-----------|-------|----------------|
| `tests/.../Api/` | Integración a nivel HTTP | `AuthenticationTests`, `ChangePasswordTests`, `LoginRateLimitTests`, `TokenRotationChainTests`, `SessionLifecycleTests`, `UserManagementTests` |
| `tests/.../Matching/` | Algoritmos de matching y concurrencia | `DeterministicMatchingStrategyTests`, `FuzzyMatchingStrategyTests`, `MatchingConcurrencyTests`, `CrossCurrencyMatchingTests` |
| `tests/.../Import/` | Corrección del parser por formato | `CsvBankStatementImporterTests`, `OfxBankStatementImporterTests`, `Mt940BankStatementImporterTests`, `NfeXmlImporterTests`, `ErpJsonImporterTests` |
| `tests/.../Workflow/` | Decisiones de aprobación y límites | `ApprovalWorkflowServiceTests`, `ApprovalAuthorizationTests` |
| `tests/.../Audit/` | Corrección del archivado | `AuditArchiveServiceTests`, `ScheduledArchivingTests` |
| `tests/.../MultiCompany/` | Aislamiento de tenant | `CompanyIsolationTests` |
| `tests/.../Currency/`, `Reports/`, `Retention/` | Conversión, reportes, política de purga | `CurrencyConversionServiceTests`, `ReportServiceTests`, `RetentionServiceTests` |

38 archivos fuente C# de prueba en total entre las suites unitarias y de integracion.

### Ejecutando las Pruebas

```bash
# Suite completa
dotnet test

# Un solo proyecto
dotnet test tests/MSRFinancialEngine.Tests/MSRFinancialEngine.Tests.csproj

# Filtrar por trait o nombre
dotnet test --filter "FullyQualifiedName~Matching"
```

### Checklist de Aceptación Manual

| # | Escenario | Resultado esperado |
|---|----------|-----------------|
| 1 | `docker compose up --build` | API saludable en `:8080/health`, Swagger accesible |
| 2 | Login con el admin sembrado | `accessToken` + `refreshToken` devueltos, `mustChangePassword: true` |
| 3 | Cambiar contraseña | La contraseña anterior se rechaza en el próximo login, otras sesiones terminadas |
| 4 | Importar el mismo CSV dos veces en secuencia | La segunda importación reporta `duplicates` igual a la cantidad de filas |
| 5 | Ejecutar matching dos veces concurrentemente para la misma empresa | La segunda llamada devuelve 409 |
| 6 | Crear una divergencia, asignarla, decidir `ManualMatch` | La divergencia pasa a `Resolved` |
| 7 | Un Approver excede su `ApprovalLimitAmount` | 403 con un mensaje explicativo |
| 8 | Acceso entre empresas vía `X-Company-Id` como no-admin | Ignorado; solo datos de la propia empresa |
| 9 | Archivar un período de auditoría, luego verificar | La verificación confirma que el hash almacenado coincide |
| 10 | Desactivar un usuario | Sus sesiones activas dejan de funcionar de inmediato |

---

</details>

## 📊 Métricas & Monitorización

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Métricas del Código

| Métrica | Valor |
|--------|-------|
| Proyectos de la solución | 5 (`Domain`, `Application`, `Infrastructure`, `Api`, `Tests`) |
| Archivos `.cs` de código fuente (`src/`) | 102 (incluyendo migraciones) |
| Archivos `.cs` de prueba | 38 |
| Controllers de la API | 12 |
| Entidades de dominio | 14 |
| Enums de dominio | 7 |
| Implementaciones de `ISourceImporter` | 5 |
| Implementaciones de `IMatchingStrategy` | 2 |
| Migraciones de EF Core | 8 |
| Background workers | 2 (`ImportJobWorker`, `RetentionWorker`) |

### Señales de Runtime (vía `EngineMetrics` / `Meter("MSRFinancialEngine")`)

| Métrica | Qué indica |
|--------|--------------------|
| `msr.transactions.imported` | Volumen normalizado por empresa |
| `msr.transactions.auto_reconciled` | Trabajo que el motor le ahorró al equipo |
| `msr.divergences.created` | Tamaño de la cola de revisión manual que se está generando |
| `msr.decisions.recorded` | Decisiones manuales, por tipo |
| `msr.exchange_rates.missing` | Tasas de FX faltantes que bloquean matches entre monedas |
| `msr.matching.duration` | Duración de las corridas del motor de matching |

> [!NOTE]
> `OpenTelemetry.Exporter.OpenTelemetryProtocol` y `OpenTelemetry.Api` deliberadamente **no** son dependencias: cada versión publicada arrastra advisories conocidos ([GHSA-4625-4j76-fww9](https://github.com/advisories/GHSA-4625-4j76-fww9), [GHSA-g94r-2vxg-569j](https://github.com/advisories/GHSA-g94r-2vxg-569j)). Las métricas siguen siendo recolectables vía la API estándar `Meter` de .NET usando un OpenTelemetry Collector fuera de proceso o un `MeterListener` personalizado.

### Comandos de Diagnóstico Útiles

```bash
# Verificación de salud (app + conectividad con Postgres)
curl -s http://localhost:8080/health

# Trazar una sola petición de extremo a extremo
curl -D - $BASE/transactions -H "Authorization: Bearer $TOKEN" \
  -H "X-Correlation-Id: request-12345"

# Inspeccionar Postgres directamente (vía el contenedor de compose)
docker exec -it msr-financial-engine-postgres psql -U msr_user -d msr_financial_engine \
  -c "SELECT status, count(*) FROM \"ImportJobs\" GROUP BY status;"

# Seguir los logs del contenedor de la API
docker logs -f msr-financial-engine-api
```

### Códigos de Resultado / Estado Estandarizados

| Código | Significado | Dónde |
|------|---------|-------|
| `200 OK` | Lectura/actualización exitosa | La mayoría de `GET`/`PUT` |
| `201 Created` | Recurso creado | `POST /companies`, `/sources`, `/users`, ... |
| `202 Accepted` | Job de importación asíncrona encolado | `POST /import/{sourceId}/async` |
| `400 Bad Request` | Fallo de validación | Forma de `ExceptionHandlingMiddleware` |
| `401 Unauthorized` | Token faltante/inválido/vencido, o refresh token filtrado | Middleware JWT, `AuthService` |
| `403 Forbidden` | Violación de rol/límite de aprobación/tenant | `ApprovalWorkflowService`, controllers |
| `409 Conflict` | Corrida de matching concurrente para la misma empresa | `PostgresMatchingRunGuard` |
| `429 Too Many Requests` | Límite de tasa de login excedido | Política "login" de `AddRateLimiter` |

---

</details>

## ⚠️ Limitaciones Conocidas

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

> [!IMPORTANT]
> Este es un motor de reconciliación real y funcional, pero varias decisiones de hardening para producción se difieren deliberadamente y se documentan en lugar de omitirse en silencio.

| Categoría | Problema | Estado |
|----------|-------|--------|
| 📊 **Observabilidad** | Sin exportador de OpenTelemetry incluido, por decisión deliberada (CVEs conocidos aguas arriba) | ➕ Intencional — recolectar vía collector externo / `MeterListener` |
| 🔓 **Revocación de tokens** | Sin lista de denegación del lado del servidor para tokens de acceso; solo los refresh tokens son revocables | ⚠️ Abierto — mitigado por un tiempo de vida corto de 60 minutos del token de acceso |
| 📄 **Validación de configuración** | Los campos `ConfigJson` son de forma libre; un JSON malformado falla en el primer uso, no al guardar | ⚠️ Abierto — agregar validación de esquema por `SourceType`/`MatchingRuleType` |
| 🗂️ **Durabilidad del archivado** | `Retention:AuditArchivePath` debe ser un volumen durable; nada impide apuntarlo a almacenamiento efímero | ⚠️ Abierto — agregar una verificación al inicio |
| 🧪 **Aislamiento de pruebas** | Algunas suites usan `EfCore.InMemory`, que no ejercita comportamiento específico de PostgreSQL (advisory locks, `SKIP LOCKED`) | ⚠️ Abierto — extender con una pista de pruebas de Postgres en contenedores |
| 🔐 **Cifrado de PII** | Email/nombre del usuario almacenados en texto claro | ⚠️ Abierto — cifrado a nivel de columna si el alcance regulatorio crece |
| Secretos locales | Compose exige `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY` y `SEED_ADMIN_PASSWORD` locales; no hay secretos predeterminados versionados. | Mantenga `.env` privado y use valores unicos en despliegues. |
| 🧾 **Tecnología de cola** | `docs/architecture.md` todavía lista una decisión de cola de mensajes (Channels vs. RabbitMQ vs. Azure Service Bus) como abierta | ✅ Corregido — resuelto en código vía la cola basada en tabla de jobs de Postgres (`FOR UPDATE SKIP LOCKED`) |
| 🌍 **Localización** | Los mensajes de la API y el documento de arquitectura están principalmente en portugués | ➕ Intencional — el dominio y la audiencia inicial son brasileños |
| 🧮 **Profundidad de reportes** | `ReportService` cubre tasa de reconciliación, antigüedad y decisiones, aún no analítica de tendencias/pronóstico | ⬜ Planeado |

> [!TIP]
> El siguiente paso de mayor valor es agregar revocación de tokens de acceso (una lista de denegación de corta duración indexada por `jti`), ya que cierra la única brecha de autenticación que aún no cubren la rotación de refresh tokens y la detección de fugas.

</details>

---

<div align="center">

---

### 💹 MSR Financial Engine

*Concilie todo, confíe en el registro de auditoría.*

[![.NET 8](https://img.shields.io/badge/Built%20with-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/Data-PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Multi-tenant](https://img.shields.io/badge/Design-Multi--tenant-6A1B9A?style=flat-square)]()
[![Auditable](https://img.shields.io/badge/Trail-Hash-Verifiable%20Audit%20Archives-2E7D32?style=flat-square)]()

<br/>

```
"Una reconciliación que no puedes auditar es solo una suposición con pasos extra.
 Concilia lo que puedas demostrar, y envía el resto a un humano."
```

</div>

## Actualización de seguridad del Compose local

Antes de ejecutar `docker compose up --build`, copie `.env.example` a `.env` y defina valores únicos para `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY` (mínimo 32 bytes) y `SEED_ADMIN_PASSWORD`. El Compose no tiene contraseñas predeterminadas y publica PostgreSQL/API solo en `127.0.0.1`. `.env` está excluido de Git; consulte [docs/security.md](docs/security.md).
