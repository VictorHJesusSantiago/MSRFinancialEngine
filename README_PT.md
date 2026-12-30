<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-Current-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-Atual-009C3B?style=for-the-badge)]()&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-README__ES.md-C60B1E?style=for-the-badge)](README_ES.md)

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
      Motor de Reconciliação Financeira Multi-Origem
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

> **Um motor de reconciliação financeira multi-tenant que ingere extratos bancários, exportações de ERP e notas fiscais de**
> **fontes heterogêneas, faz o matching automático das transações e encaminha o que não bate para revisão humana.**

<br/>

![Controllers](https://img.shields.io/badge/Controllers-12-512BD4?style=flat-square)
![Import Formats](https://img.shields.io/badge/Import%20Formats-5-2496ED?style=flat-square)
![Test Files](https://img.shields.io/badge/Test%20Files-38-5C2D91?style=flat-square)
![Migrations](https://img.shields.io/badge/EF%20Migrations-8-336791?style=flat-square)
![Projects](https://img.shields.io/badge/Solution%20Projects-5-512BD4?style=flat-square)

</div>

---

## 📑 Índice

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ Sistema**
- [Visão Geral](#-visão-geral)
- [Arquitetura do Sistema](#-arquitetura-do-sistema)
- [Stack Tecnológica](#-stack-tecnológica)
- [Padrões de Projeto](#-padrões-de-projeto-aplicados)
- [Estrutura do Projeto](#-estrutura-do-projeto)

**📦 Módulos**
- [Domain](#-domain--entidades--enums)
- [Application — Import](#-import--ingestão-de-origens)
- [Application — Matching](#-motor-de-matching)
- [Application — Workflow](#-workflow--aprovações-e-decisões)
- [Application — Audit & Reports](#-auditoria--relatórios)
- [Application — Currency & Retention](#-moeda--retenção)
- [Infrastructure](#-infrastructure--persistência--auth)
- [Api](#-api--controllers--middleware)

</td>
<td valign="top" width="50%">

**💼 Negócio**
- [Regras de Negócio](#-regras-de-negócio)
- [Requisitos Funcionais](#-requisitos-funcionais)
- [Requisitos Não Funcionais](#-requisitos-não-funcionais)

**📐 Design**
- [Modelo de Dados](#-modelo-de-dados)
- [Fluxos do Sistema](#-fluxos-do-sistema)
- [Fluxo de Import Assíncrono](#fluxo-de-import-assíncrono)
- [Fluxo de Execução do Matching](#fluxo-de-execução-do-matching)
- [Rotação de Refresh Token](#fluxo-de-rotação-de-refresh-token)

**🔐 Segurança & Operação**
- [Segurança](#-segurança)
- [Instalação & Execução](#-instalação--execução)
- [Testes Automatizados](#-testes-automatizados)
- [Métricas & Monitoramento](#-métricas--monitoramento)
- [Limitações Conhecidas](#-limitações-conhecidas)

</td>
</tr>
</table>

---

</details>

## 🌟 Visão Geral

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

O **MSR Financial Engine** é uma Web API em .NET 8 / ASP.NET Core que ingere extratos bancários, exportações de ERP e notas fiscais eletrônicas de fontes heterogêneas, normaliza tudo em um único modelo canônico de transação e reconcilia automaticamente por meio de uma combinação de **regras determinísticas** e **matching difuso (fuzzy)**. Tudo o que o motor não consegue casar com confiança vira uma `Divergence`, encaminhada a um revisor humano, com uma trilha de auditoria completa por trás de cada decisão automatizada e manual.

O sistema foi construído **multi-tenant e multi-moeda desde a primeira migration**: toda entidade transacional carrega um `CompanyId`, o isolamento é imposto centralmente por meio de global query filters do EF Core em vez de depender de convenção em cada consulta, e a conversão de moeda sempre usa a taxa de câmbio histórica registrada para a data da transação, nunca a taxa atual, de modo que uma reconciliação continue auditável meses depois.

A solução segue uma **direção de dependência em camadas** estrita — `Api → Infrastructure → Application → Domain` — em que `Domain` não depende de nada e `Application` depende apenas de abstrações (`IRepository<T>`), nunca do EF Core diretamente. Isso mantém o núcleo de matching e normalização testável e livre de preocupações de infraestrutura.

### 🎯 Objetivos do Sistema

| Objetivo | Descrição |
|-----------|-------------|
| 📥 **Ingestão multi-formato** | Faz o parse de CSV, OFX, MT940, JSON de ERP e XML de NF-e para um único formato canônico via `ISourceImporter` |
| Imports idempotentes | Fingerprints SHA-256 ignoram registros iguais em reimports sequenciais; corrida de gravacao concorrente permanece registrada como M5. |
| 🎯 **Matching determinístico** | Comparação por chave exata (documento de referência, ou valor + data dentro de tolerância) roda primeiro e de forma barata |
| 🧮 **Matching difuso (fuzzy)** | Score ponderado combinando similaridade de descrição (60%), proximidade de valor (25%) e proximidade de data (15%) |
| ⚖️ **Workflow de divergência** | Transações sem match viram registros `Divergence` com motivo tipado, atribuíveis e auditáveis |
| 🏢 **Isolamento multi-empresa** | Filtragem por `CompanyId` imposta na camada de acesso a dados via global query filters do EF Core |
| 💱 **Multi-moeda, câmbio auditável** | A conversão usa a taxa de câmbio armazenada para a data da própria transação, nunca a taxa de hoje |
| 🔐 **Auth JWT com rotação** | Access + refresh tokens, rotação de refresh e revogação de sessão completa ao reutilizar um token revogado |
| Historico de auditoria verificavel | Acoes relevantes gravam um AuditEvent; copias arquivadas podem ser verificadas por hash. |
| Imports assincronos e resistentes a falhas | Uploads enviados pela rota assincrona viram linhas ImportJob reivindicadas com FOR UPDATE SKIP LOCKED, seguras entre reinicializacoes. |

---

</details>

## 🏗️ Arquitetura do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Diagrama de Módulos

```mermaid
flowchart TB
    subgraph API["🌐  CAMADA API — MSRFinancialEngine.Api"]
        direction LR
        CTRL["Controllers\n─────────────\nAuth · Transactions · Import\nMatchingRules · Divergences\nReports · Users · Companies"]
        MW["Middleware\n─────────────\nRequestContext\nExceptionHandling\nCompanyContext"]
    end

    subgraph APP["⚙️  CAMADA APPLICATION — MSRFinancialEngine.Application"]
        direction TB
        IMPORT["📥 Import\nISourceImporter\nCsv · Ofx · Mt940\nErpJson · NfeXml"]
        MATCH["🎯 Matching\nMatchingEngine\nDeterministic + Fuzzy\nStrategies"]
        WF["✅ Workflow\nApprovalWorkflowService\nDecisões baseadas em papel"]
        AUDIT["📝 Audit & Reports\nAuditService\nReportService"]
        CUR["💱 Currency\nCurrencyConversionService"]
    end

    subgraph DOM["🧬  CAMADA DOMAIN — MSRFinancialEngine.Domain"]
        ENT["Entities & Enums\n─────────────────\nCanonicalTransaction\nMatchCandidate · Divergence\nApplicationUser · Company"]
    end

    subgraph INFRA["🗄️  CAMADA INFRASTRUCTURE — MSRFinancialEngine.Infrastructure"]
        direction LR
        EF["EfRepository\nFinancialEngineDbContext\nGlobal query filters"]
        WORK["Background Workers\nImportJobWorker\nRetentionWorker"]
        AUTHI["Auth\nJwtTokenIssuer\nDatabaseSeeder"]
    end

    subgraph EXT["🐘  EXTERNO"]
        PG[("PostgreSQL 16\nadvisory locks\nFOR UPDATE SKIP LOCKED")]
        FS[("Sistema de Arquivos\nArquivo de auditoria JSONL\nStaging de import")]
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

### Camadas da Arquitetura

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
        D1["Entities · Enums\nSem dependências"]
    end

    L1 --> L2 --> L3 --> L4

    style L1 fill:#1565C0,color:#fff
    style L2 fill:#2E7D32,color:#fff
    style L3 fill:#6A1B9A,color:#fff
    style L4 fill:#BF360C,color:#fff
```

---

</details>

## 🛠️ Stack Tecnológica

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

<table>
<thead>
<tr>
<th>Camada</th>
<th>Tecnologia</th>
<th>Versão</th>
<th>Finalidade</th>
</tr>
</thead>
<tbody>
<tr>
<td rowspan="2"><strong>🧠 Linguagem / Runtime</strong></td>
<td>C# / .NET</td>
<td>net8.0</td>
<td>Target framework em todos os cinco projetos</td>
</tr>
<tr>
<td>Nullable + ImplicitUsings</td>
<td>enabled</td>
<td>Habilitado em toda a solução, em cada <code>.csproj</code></td>
</tr>
<tr>
<td rowspan="2"><strong>🌐 Web</strong></td>
<td>ASP.NET Core Web API</td>
<td>net8.0</td>
<td>API REST baseada em controllers, hospedada em <code>MSRFinancialEngine.Api</code></td>
</tr>
<tr>
<td>Swashbuckle.AspNetCore</td>
<td>6.7.3</td>
<td>UI OpenAPI/Swagger com esquema de segurança bearer-token</td>
</tr>
<tr>
<td rowspan="4"><strong>🗄️ Persistência</strong></td>
<td>PostgreSQL</td>
<td>16-alpine (Docker)</td>
<td>Armazenamento relacional primário</td>
</tr>
<tr>
<td>Npgsql.EntityFrameworkCore.PostgreSQL</td>
<td>8.0.10</td>
<td>Provider do EF Core para PostgreSQL</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore</td>
<td>8.0.10</td>
<td>ORM, migrations, global query filters</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore.Design</td>
<td>8.0.10</td>
<td>Ferramentas de migration (<code>dotnet ef</code>)</td>
</tr>
<tr>
<td rowspan="2"><strong>🔐 Auth</strong></td>
<td>Microsoft.AspNetCore.Authentication.JwtBearer</td>
<td>8.0.10</td>
<td>Middleware de autenticação bearer-token</td>
</tr>
<tr>
<td>System.IdentityModel.Tokens.Jwt</td>
<td>8.1.2</td>
<td>Emissão de token (<code>JwtTokenIssuer</code>) e validação</td>
</tr>
<tr>
<td rowspan="2"><strong>🚦 Resiliência</strong></td>
<td>System.Threading.RateLimiting</td>
<td>net8.0 built-in</td>
<td>Rate limiter de janela fixa no endpoint de login</td>
</tr>
<tr>
<td>Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore</td>
<td>8.0.10</td>
<td>Endpoint <code>/health</code>, checa conectividade com o BD</td>
</tr>
<tr>
<td rowspan="2"><strong>📊 Observabilidade</strong></td>
<td>System.Diagnostics.Metrics (<code>Meter</code>)</td>
<td>net8.0 built-in</td>
<td><code>EngineMetrics</code> — contadores agnósticos de provider, sem dependência de exportador OTel</td>
</tr>
<tr>
<td>X-Correlation-Id</td>
<td>custom</td>
<td>Rastreamento de requisição ponta a ponta via <code>RequestContextMiddleware</code></td>
</tr>
<tr>
<td rowspan="3"><strong>🧪 Testes</strong></td>
<td>xunit</td>
<td>2.5.3</td>
<td>Framework de testes unitários e de integração</td>
</tr>
<tr>
<td>Microsoft.AspNetCore.Mvc.Testing</td>
<td>8.0.10</td>
<td><code>WebApplicationFactory</code> em memória para testes de API</td>
</tr>
<tr>
<td>Microsoft.EntityFrameworkCore.InMemory</td>
<td>8.0.10</td>
<td>Provider em memória para testes unitários rápidos</td>
</tr>
<tr>
<td rowspan="2"><strong>📦 Deploy</strong></td>
<td>Docker / Dockerfile</td>
<td>—</td>
<td><code>src/MSRFinancialEngine.Api/Dockerfile</code>, build multi-stage</td>
</tr>
<tr>
<td>docker-compose</td>
<td>—</td>
<td><code>docker-compose.yml</code> — Postgres 16 + API, subida com um comando</td>
</tr>
</tbody>
</table>

---

</details>

## 🎨 Padrões de Projeto Aplicados

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| Padrão | Onde | Motivação |
|---------|-------|-----------|
| 🧩 **Strategy** | `ISourceImporter` (`CsvBankStatementImporter`, `OfxBankStatementImporter`, `Mt940BankStatementImporter`, `ErpJsonImporter`, `NfeXmlImporter`) | Novos formatos de import se encaixam sem tocar no núcleo de normalização ou matching |
| 🧩 **Strategy** | `IMatchingStrategy` (`DeterministicMatchingStrategy`, `FuzzyMatchingStrategy`) | Algoritmos de matching são intercambiáveis e testáveis de forma independente |
| 🏭 **Factory** | `SourceImporterFactory` | Resolve o `ISourceImporter` correto a partir de um valor do enum `SourceType` |
| 📚 **Repository** | `IRepository<T>` / `EfRepository<T>` | A camada Application nunca referencia `DbContext` diretamente, mantendo-a agnóstica ao EF |
| 🧱 **Layered / Clean Architecture** | Estrutura da solução `Api → Infrastructure → Application → Domain` | As dependências apontam apenas para dentro; `Domain` não tem referências |
| 🚦 **Pipeline de Middleware** | `RequestContextMiddleware`, `ExceptionHandlingMiddleware`, `CompanyContextMiddleware` | Preocupações transversais (correlation id, formato de erro, escopo de tenant) compostas declarativamente |
| 🔎 **Global Query Filter (multi-tenancy)** | `FinancialEngineDbContext` + `EntityConfigurations` | Isolamento de empresa imposto uma única vez, centralmente, em vez de disciplina por consulta |
| 🗃️ **Unit of Work (implícito)** | `FinancialEngineDbContext.SaveChangesAsync` por escopo de requisição | Cada requisição HTTP confirma uma única transação consistente |
| Idempotent Consumer | Fingerprint SHA-256 da transacao conferido antes da insercao | Reimports sequenciais ignoram linhas conhecidas; duplicatas concorrentes continuam como corrida M5. |
| 🏗️ **Background Worker (Competing Consumers)** | `ImportJobWorker`, `RetentionWorker` com `FOR UPDATE SKIP LOCKED` | Múltiplas instâncias da API podem processar a mesma fila de jobs sem processamento duplicado |
| 🛡️ **Guard Clause** | Checagens de papel/empresa em todo o `ApprovalWorkflowService`, controllers | Falhas de autorização retornam 403 explícitos em vez de degradar silenciosamente |

---

</details>

## 📁 Estrutura do Projeto

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

```
MSRFinancialEngine/
│
├── 📄 MSRFinancialEngine.slnx           # Arquivo de solução (5 projetos)
├── 📄 NuGet.Config                      # Configuração de fontes de pacotes
├── 📄 docker-compose.yml                # Postgres 16 + API, subida com um comando
├── 📄 .gitignore
├── 📂 .github/workflows/
│   └── 📄 ci.yml                        # Pipeline de CI
│
├── 📂 docs/
│   └── 📄 architecture.md               # Notas de design originais (PT-BR), mapa de módulos, modelo de dados, roadmap
│
├── 📂 src/
│   ├── 📂 MSRFinancialEngine.Domain/           # Entidades e enums, zero dependências
│   │   ├── 📂 Entities/                        # 14 classes de entidade (Company, CanonicalTransaction, ...)
│   │   ├── 📄 Enums.cs                         # SourceType, MatchingRuleType, UserRole, ...
│   │   └── 📄 MSRFinancialEngine.Domain.csproj
│   │
│   ├── 📂 MSRFinancialEngine.Application/      # Casos de uso, sem referência ao EF Core
│   │   ├── 📂 Abstractions/                    # ICompanyContext, IRepository, PagedResult
│   │   ├── 📂 Audit/                           # AuditService, AuditArchiveService
│   │   ├── 📂 Auth/                            # AuthService, IPasswordHasher, Pbkdf2PasswordHasher
│   │   ├── 📂 Currency/                        # CurrencyConversionService
│   │   ├── 📂 Import/                          # 5 implementações de ISourceImporter + ImportService/ImportJobService
│   │   ├── 📂 Matching/                        # MatchingEngine, 2 implementações de IMatchingStrategy
│   │   ├── 📂 Observability/                   # EngineMetrics (System.Diagnostics.Metrics)
│   │   ├── 📂 Reports/                         # ReportService, ReportModels
│   │   ├── 📂 Retention/                       # RetentionService
│   │   └── 📂 Workflow/                        # ApprovalWorkflowService
│   │
│   ├── 📂 MSRFinancialEngine.Infrastructure/   # EF Core, workers, JWT, wiring de DI
│   │   ├── 📂 Audit/                           # FileSystemAuditArchiveStore
│   │   ├── 📂 Auth/                            # DatabaseSeeder, JwtTokenIssuer, JwtOptions
│   │   ├── 📂 Import/                          # ImportJobWorker, PostgresImportJobClaimer
│   │   ├── 📂 Persistence/                     # FinancialEngineDbContext, EfRepository, 8 migrations
│   │   ├── 📂 Retention/                       # RetentionWorker
│   │   └── 📄 DependencyInjection.cs           # AddFinancialEngineInfrastructure()
│   │
│   └── 📂 MSRFinancialEngine.Api/              # Host ASP.NET Core
│       ├── 📂 Controllers/                     # 12 controllers (Auth, Transactions, Import, ...)
│       ├── 📂 Middleware/                      # RequestContext, ExceptionHandling, CompanyContext
│       ├── 📄 Program.cs                       # Wiring de DI, setup de JWT, migration na inicialização, seeding
│       ├── 📄 Dockerfile                       # Build multi-stage
│       ├── 📄 appsettings.json / .Development.json
│       └── 📄 MSRFinancialEngine.Api.http      # Coleção de requisições HTTP manuais
│
├── 📂 tests/
│   └── 📂 MSRFinancialEngine.Tests/            # 38 arquivos-fonte C# de teste (xUnit)
│       ├── 📂 Api/                             # Testes de integração via ApiTestFactory
│       ├── 📂 Audit/, Currency/, Import/, Matching/, MultiCompany/, Reports/, Retention/, Workflow/
│
├── 📄 README.md                          # 🇺🇸 Inglês (principal)
├── 📄 README_PT.md                       # 🇧🇷 Português
└── 📄 README_ES.md                       # 🇪🇸 Español
```

---

</details>

## 📦 Módulos do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### 🧬 Domain — Entidades & Enums

O projeto `MSRFinancialEngine.Domain` não tem referências a outros projetos. Ele define o vocabulário que todas as outras camadas falam.

| Grupo | Membros |
|-------|---------|
| Entidades financeiras | `Company`, `Source`, `RawTransaction`, `CanonicalTransaction`, `ExchangeRate` |
| Entidades de matching | `MatchingRule`, `MatchCandidate`, `Divergence`, `ApprovalDecision` |
| Entidades de identidade | `ApplicationUser`, `RefreshToken` |
| Entidades operacionais | `ImportJob`, `AuditEvent`, `AuditArchive` |
| Enums | `SourceType`, `MatchingRuleType`, `MatchCandidateStatus`, `DivergenceReason`, `DivergenceStatus`, `ApprovalDecisionType`, `UserRole` |

---

### 📥 Import — Ingestão de Origens

`ISourceImporter` é implementado uma vez por formato externo; `SourceImporterFactory` resolve o correto a partir do `SourceType` de uma origem.

| Importador | `SourceType` | Formato | Exemplo de config |
|----------|--------------|--------|-----------------|
| `CsvBankStatementImporter` | `BankStatementCsv` (0) | Extrato bancário CSV | `{"delimiter":",","dateFormat":"yyyy-MM-dd","hasHeader":true,"defaultCurrency":"BRL"}` |
| `OfxBankStatementImporter` | `BankStatementOfx` (1) | Extrato bancário OFX | `{"defaultCurrency":"BRL"}` |
| `ErpJsonImporter` | `ErpJson` (2) | Exportação JSON de ERP | `{}` |
| `NfeXmlImporter` | `InvoiceXmlNfe` (3) | Nota fiscal eletrônica brasileira em XML (NF-e) | `{"defaultCurrency":"BRL"}` |
| `Mt940BankStatementImporter` | `BankStatementMt940` (4) | Extrato bancário SWIFT MT940 | `{"defaultCurrency":"BRL"}` |

O `ImportService` orquestra imports síncronos; `ImportJobService` e `IImportJobClaimer` (`PostgresImportJobClaimer`) conduzem o caminho assíncrono. `ReprocessService` cuida da invalidação de origem e reimportação. Todo registro bruto produzido é um `RawImportedTransaction` intermediário, com hash calculado para idempotência antes de virar uma `CanonicalTransaction`.

---

### 🎯 Motor de Matching

`MatchingEngine` executa as implementações de `IMatchingStrategy` na ordem de `MatchingRule.Priority`, dentro de um `MatchingContext`.

| Estratégia | Classe | Lógica |
|----------|-------|-------|
| Determinística | `DeterministicMatchingStrategy` | Match exato de `ReferenceDoc` pontua 1.0; valor + data dentro da tolerância pontua 0.95 |
| Difusa (fuzzy) | `FuzzyMatchingStrategy` | Combinação ponderada: similaridade de descrição 60% (`StringSimilarity`), proximidade de valor 25%, proximidade de data 15% |

Classes de apoio: `AmountComparer` (tolerância e tratamento de `matchOppositeSigns`), `DivergenceReasonAnalyzer` (atribui um `DivergenceReason` quando nada casa), `IMatchingRunGuard` / `PostgresMatchingRunGuard` (advisory lock do PostgreSQL garantindo uma execução de matching por vez por empresa — uma segunda chamada concorrente recebe **409**).

Pares com score ≥ 0.98 são auto-aprovados (`MatchCandidateStatus.AutoApproved`); os demais viram candidatos `PendingReview`; transações sem nenhum candidato viram uma `Divergence`.

---

### ✅ Workflow — Aprovações e Decisões

`ApprovalWorkflowService` (`IApprovalWorkflowService`) implementa o lado humano-no-loop da reconciliação.

| Capacidade | Detalhe |
|-----------|--------|
| Atribuição | Uma `Divergence` é atribuída a um usuário específico para revisão |
| Tipos de decisão | `AcceptSuggestion`, `ManualMatch`, `MarkNotReconcilable` (`ApprovalDecisionType`) |
| Autorização | A decisão é sempre atribuída ao chamador autenticado; `userId` nunca é aceito no corpo da requisição |
| Limite de aprovação | O papel `Approver` é limitado por `ApprovalLimitAmount` (nulo = ilimitado); tentativas acima do limite retornam 403 |

---

### 📝 Auditoria & Relatórios

| Serviço | Responsabilidade |
|---------|----------------|
| `AuditService` | Grava um `AuditEvent` imutável para todo import, match, atribuição e decisão |
| `AuditArchiveService` | Copia um intervalo de datas de eventos de auditoria para um arquivo JSON Lines (`FileSystemAuditArchiveStore`), registra um hash SHA-256, marca cada evento com `ArchivedAtUtc` |
| `ReportService` | Taxa de reconciliação, aging de divergências, histórico de decisões por usuário, exportação de auditoria |

O arquivamento é por evento, não por janela: um evento que chega atrasado dentro de um período já arquivado é capturado na próxima passagem, em vez de ser silenciosamente ignorado.

---

### 💱 Moeda & Retenção

`CurrencyConversionService` (`ICurrencyConversionService`) converte usando o `ExchangeRate` armazenado para a data da própria transação — nunca a taxa de hoje — de modo que uma reconciliação continue reproduzível. O matching entre moedas diferentes (`crossCurrency: true` em uma regra) converte ambos os lados para a moeda-base da empresa antes de comparar; uma transação em moeda estrangeira sem taxa para sua data vira uma `Divergence` com motivo `CurrencyMismatch`, em vez de ser casada às cegas.

`RetentionService` / `RetentionWorker` purgam apenas refresh tokens revogados/expirados e jobs de import finalizados, em um horizonte configurável (`RefreshTokenDays`, `ImportJobDays`). `AuditEventDays: 0` é o padrão e desabilita completamente a purga de auditoria, já que evidências de compliance nunca devem desaparecer sem uma política de negócio explícita.

---

### 🗄️ Infrastructure — Persistência & Auth

| Componente | Papel |
|-----------|------|
| `FinancialEngineDbContext` | Contexto do EF Core; global query filters aplicam isolamento por `CompanyId` automaticamente quando `ICompanyContext` carrega um tenant |
| `EfRepository<T>` | Implementação genérica de `IRepository<T>`, o único lugar onde a camada Application toca o EF Core indiretamente |
| `EntityConfigurations` | Mapeamentos via Fluent API para todas as entidades |
| Migrations (8) | `InitialCreate` → `FixTransactionDateColumnType` → `AddUserRolesAndApprovalLimits` → `AddUserPasswordHash` → `AddRefreshTokensAndLoginLockout` → `AddImportJobs` → `AddAuditArchives` → `AddAuditEventArchivedMark` |
| `JwtTokenIssuer` | Emite tokens de access (60 min) e refresh (7 dias) |
| `Pbkdf2PasswordHasher` | Hash de senha baseado em PBKDF2 (`IPasswordHasher`) |
| `DatabaseSeeder` | Cria o primeiro usuário `Admin` na inicialização com base vazia, a partir da configuração `SeedAdmin` |
| `DependencyInjection.cs` | `AddFinancialEngineInfrastructure()` — método de extensão único de composition root |

---

### 🌐 Api — Controllers & Middleware

12 controllers sob `api/[controller]`: `Auth`, `Companies`, `Divergences`, `ExchangeRates`, `Import`, `MatchCandidates`, `MatchingRules`, `Reports`, `Sources`, `Transactions`, `Users`, além de endpoints de execução de matching em `Transactions`/`Divergences`. Ordem do pipeline em `Program.cs`: redirecionamento HTTPS → `RequestContextMiddleware` (correlation id) → `ExceptionHandlingMiddleware` → rate limiter → autenticação → `CompanyContextMiddleware` (resolução de tenant) → autorização → controllers → `/health`.

---

</details>

## 💼 Regras de Negócio

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### 🔐 Regras de Autenticação & Sessão

| # | Regra | Aplicação |
|---|------|-------------|
| RN-01 | Todo endpoint exige um bearer token, exceto `POST /api/auth/login` e `GET /health` | `[Authorize]` por padrão via `AddAuthorization()` |
| RN-02 | Uma conta é bloqueada após `MaxFailedLoginAttempts` (padrão 5) falhas consecutivas | `AuthService`, `LockoutMinutes` (padrão 15) |
| RN-03 | O login também tem rate limit por IP de origem (padrão 10/min) | Política de janela fixa do `AddRateLimiter`, retorna 429 |
| RN-04 | Um login bem-sucedido zera o contador de falhas | `AuthService.Login` |
| RN-05 | Refresh tokens são rotacionados: cada renovação revoga o token recém-usado | `AuthService.Refresh` |
| RN-06 | A reutilização de um refresh token já revogado revoga **todas** as sessões daquele usuário | `AuthService.Refresh` — resposta de detecção de vazamento |
| RN-07 | Um admin recém-criado é marcado com `mustChangePassword: true` | `DatabaseSeeder` |

### 🏢 Regras de Multi-Tenancy

| # | Regra | Aplicação |
|---|------|-------------|
| RN-08 | A empresa ativa sempre vem da claim do JWT, nunca de um parâmetro do cliente | `CompanyContextMiddleware` |
| RN-09 | A sobreposição do header `X-Company-Id` só é honrada para usuários `Admin` sem empresa fixa | `CompanyContextMiddleware` |
| RN-10 | Sem um contexto de empresa resolvido, nenhum filtro de tenant é aplicado (jobs internos, operações de admin) | Global query filter do `FinancialEngineDbContext` |
| RN-11 | Consultas deliberadamente entre empresas exigem `IgnoreQueryFilters()` explícito | `FinancialEngineDbContext` |

### 📥 Regras de Import

| # | Regra | Aplicação |
|---|------|-------------|
| RN-12 | Reimportar um registro idêntico é um no-op, detectado pelo hash SHA-256 | Hashing em `ImportService` / `RawImportedTransaction` |
| RN-13 | Uma `Source` inativa (`active: false`) recusa novos imports, síncronos ou assíncronos | `ImportService`, `ImportJobService` |
| RN-14 | Invalidar uma origem apaga apenas suas transações **não reconciliadas** e as divergências correspondentes | `ReprocessService` |
| RN-15 | Jobs de import assíncronos presos em `Running` além de `StaleJobMinutes` são recolocados na fila na inicialização | `ImportJobWorker` |
| RN-16 | A reivindicação de job usa `FOR UPDATE SKIP LOCKED` para que nenhuma instância processe o mesmo job duas vezes | `PostgresImportJobClaimer` |

### 🎯 Regras de Matching & Aprovação

| # | Regra | Aplicação |
|---|------|-------------|
| RN-17 | Uma execução de matching é exclusiva por empresa; uma segunda execução concorrente retorna 409 | `PostgresMatchingRunGuard` — advisory lock do PostgreSQL |
| RN-18 | Pares com score ≥ 0.98 são auto-aprovados; os demais são candidatos pendentes | `MatchingEngine` |
| RN-19 | Uma transação em moeda estrangeira sem taxa de câmbio para sua data nunca é casada às cegas | `CurrencyConversionService` → `DivergenceReason.CurrencyMismatch` |
| RN-20 | Uma decisão é sempre atribuída ao chamador autenticado, nunca a um parâmetro do corpo | `ApprovalWorkflowService`, `DivergencesController` |
| RN-21 | Um `Approver` não pode decidir além do seu `ApprovalLimitAmount` | `ApprovalWorkflowService` — retorna 403 com motivo |
| RN-22 | Desativar um usuário revoga suas sessões ativas imediatamente | `UsersController` / `AuthService` |
| RN-23 | Um `Admin` não pode se autodesativar | `UsersController` |

---

</details>

## ✅ Requisitos Funcionais

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| ID | Requisito | Prioridade | Status |
|----|-------------|----------|--------|
| **RF-01** | O sistema deve autenticar usuários via `POST /api/auth/login` e emitir access + refresh tokens | 🔴 Alta | ✅ Implementado |
| **RF-02** | O sistema deve rotacionar refresh tokens a cada `POST /api/auth/refresh` | 🔴 Alta | ✅ Implementado |
| **RF-03** | O sistema deve permitir que um usuário altere sua própria senha e encerre outras sessões | 🟡 Média | ✅ Implementado |
| **RF-04** | O sistema deve importar extratos bancários nos formatos CSV, OFX e MT940 | 🔴 Alta | ✅ Implementado |
| **RF-05** | O sistema deve importar dados de ERP em formato JSON | 🔴 Alta | ✅ Implementado |
| **RF-06** | O sistema deve importar notas fiscais eletrônicas brasileiras (NF-e) em formato XML | 🟡 Média | ✅ Implementado |
| **RF-07** | O sistema deve rejeitar imports duplicados via hashing de conteúdo | 🔴 Alta | ✅ Implementado |
| **RF-08** | O sistema deve suportar jobs de importacao assincrona para uploads e retornar 202 | Media | Implementado |
| **RF-09** | O sistema deve expor o status do job de import via `GET /api/import/jobs/{id}` | 🟡 Média | ✅ Implementado |
| **RF-10** | O sistema deve executar o matching determinístico antes do matching difuso | 🔴 Alta | ✅ Implementado |
| **RF-11** | O sistema deve calcular um score de matching difuso a partir de descrição, valor e data | 🔴 Alta | ✅ Implementado |
| **RF-12** | O sistema deve auto-aprovar candidatos de match com score ≥ 0.98 | 🟡 Média | ✅ Implementado |
| **RF-13** | O sistema deve criar uma `Divergence` para toda transação sem match | 🔴 Alta | ✅ Implementado |
| **RF-14** | O sistema deve permitir atribuir uma divergência a um usuário específico | 🔴 Alta | ✅ Implementado |
| **RF-15** | O sistema deve permitir decidir uma divergência (aceitar / match manual / não reconciliável) | 🔴 Alta | ✅ Implementado |
| **RF-16** | O sistema deve impor limites de aprovação por papel | 🟡 Média | ✅ Implementado |
| **RF-17** | O sistema deve suportar matching entre moedas usando taxas de câmbio armazenadas | 🟡 Média | ✅ Implementado |
| **RF-18** | O sistema deve isolar todas as consultas por empresa via o tenant derivado do JWT | 🔴 Alta | ✅ Implementado |
| **RF-19** | O sistema deve registrar um evento de auditoria para cada acao relevante | Alta | Implementado |
| **RF-20** | O sistema deve exportar eventos de auditoria para um intervalo de datas | 🟡 Média | ✅ Implementado |
| **RF-21** | O sistema deve arquivar eventos de auditoria em um armazenamento de arquivo durável, com verificação por hash | 🟡 Média | ✅ Implementado |
| **RF-22** | O sistema deve suportar arquivamento automático agendado de auditoria | 🟢 Baixa | ✅ Implementado |
| **RF-23** | O sistema deve purgar apenas refresh tokens revogados/expirados e jobs de import finalizados | 🟢 Baixa | ✅ Implementado |
| **RF-24** | O sistema deve reportar a taxa de reconciliação automática por empresa | 🟡 Média | ✅ Implementado |
| **RF-25** | O sistema deve paginar todos os endpoints de listagem, limitando o tamanho de página a 200 | 🟡 Média | ✅ Implementado |

---

</details>

## ⚡ Requisitos Não Funcionais

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| ID | Categoria | Requisito | Meta |
|----|----------|-------------|--------|
| **RNF-01** | ⚡ Performance | A passagem de matching determinístico é O(n) por regra, ordenada por prioridade | linear por regra, buscas indexadas |
| **RNF-02** | 🔐 Segurança | A chave de assinatura JWT deve ter pelo menos 32 bytes; a aplicação se recusa a iniciar caso contrário | imposto em `Program.cs` na inicialização |
| **RNF-03** | 🔐 Segurança | Senhas com hash via PBKDF2, nunca armazenadas em texto puro | `Pbkdf2PasswordHasher` |
| **RNF-04** | 🔐 Segurança | Endpoint de login com rate limit por IP | 10 requisições/minuto por padrão |
| **RNF-05** | 🧱 Confiabilidade | Jobs de import sobrevivem a reinicializações da aplicação | a tabela de jobs é a fila, não a memória |
| **RNF-06** | 🧱 Confiabilidade | Nenhum arquivo é processado duas vezes entre instâncias | `FOR UPDATE SKIP LOCKED` |
| **RNF-07** | 🧱 Confiabilidade | Execuções de matching não podem entrar em corrida dentro da mesma empresa | advisory lock do PostgreSQL, entre instâncias |
| **RNF-08** | 📊 Observabilidade | Toda resposta carrega `X-Correlation-Id` | `RequestContextMiddleware` |
| **RNF-09** | 📊 Observabilidade | Contadores centrais expostos via a API padrão `Meter` do .NET | `EngineMetrics`, agnóstico de exportador |
| **RNF-10** | 🔐 Compliance | Eventos de auditoria nunca são apagados silenciosamente; a purga exige configuração explícita | padrão `AuditEventDays: 0` |
| **RNF-11** | 🔐 Compliance | Cópias arquivadas de auditoria são verificáveis por hash | SHA-256 por arquivo de arquivamento |
| **RNF-12** | 🌍 Portabilidade | Roda de forma idêntica via `docker compose up` ou `dotnet run` local | `docker-compose.yml` + variáveis de ambiente documentadas |
| **RNF-13** | 🧪 Testabilidade | A camada Application não tem dependência direta do EF Core | abstração `IRepository<T>` |
| **RNF-14** | 🧪 Testabilidade | Testes de integração da API rodam contra um `WebApplicationFactory` isolado | `ApiTestFactory` |
| **RNF-15** | 📦 Manutenibilidade | A solução impõe uma direção de dependência estritamente para dentro | camadas de 4 projetos, `Domain.csproj` sem referências |
| **RNF-16** | ⚙️ Configurabilidade | Intervalos de retenção e de workers são configuráveis externamente | seções `Retention`, `ImportWorker`, `Auth` do `appsettings.json` |

---

</details>

## 🗄️ Modelo de Dados

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Diagrama Entidade-Relacionamento

```mermaid
erDiagram
    COMPANY ||--o{ SOURCE : "possui"
    COMPANY ||--o{ CANONICAL_TRANSACTION : "escopa"
    COMPANY ||--o{ MATCHING_RULE : "configura"
    COMPANY ||--o{ APPLICATION_USER : "emprega"
    SOURCE ||--o{ RAW_TRANSACTION : "produz"
    SOURCE ||--o{ IMPORT_JOB : "enfileira"
    RAW_TRANSACTION ||--|| CANONICAL_TRANSACTION : "normaliza para"
    CANONICAL_TRANSACTION ||--o{ MATCH_CANDIDATE : "participa de"
    MATCHING_RULE ||--o{ MATCH_CANDIDATE : "gera"
    CANONICAL_TRANSACTION ||--o| DIVERGENCE : "levanta"
    DIVERGENCE ||--o{ APPROVAL_DECISION : "resolvida por"
    APPLICATION_USER ||--o{ APPROVAL_DECISION : "toma"
    APPLICATION_USER ||--o{ REFRESH_TOKEN : "possui"
    APPLICATION_USER ||--o{ AUDIT_EVENT : "dispara"
    AUDIT_EVENT }o--o| AUDIT_ARCHIVE : "copiado para"
    EXCHANGE_RATE }o--|| COMPANY : "converte para"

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
        string Hash "chave de idempotência SHA-256"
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

### Modelo de Isolamento Multi-Tenancy

| Mecanismo | Detalhe |
|-----------|--------|
| Origem do filtro | `ICompanyContext`, populado pelo `CompanyContextMiddleware` a partir da claim do JWT ou de um header `X-Company-Id` restrito a admin |
| Ponto de aplicação | Global query filter do EF Core em `FinancialEngineDbContext` — aplica-se a todo `DbSet` multi-tenant |
| Válvula de escape | `IgnoreQueryFilters()`, usada apenas por jobs internos e operações administrativas explicitamente entre empresas |
| Contexto ausente | Nenhum filtro aplicado — reservado para workers em background operando entre empresas |

### Chaves de Configuração (`appsettings.json`)

| Seção | Chave | Padrão | Finalidade |
|---------|-----|---------|---------|
| `Jwt` | `SigningKey` / `Issuer` / `Audience` | — (obrigatório, ≥32 bytes) | Assinatura e validação de token |
| `ConnectionStrings` | `Postgres` | — (obrigatória por variável de ambiente ou secret manager) | Conexão PostgreSQL; o repositório não inclui senha padrão |
| `SeedAdmin` | `Email` / `Password` | — | Primeiro administrador criado em banco de dados vazio |
| `Auth` | `MaxFailedLoginAttempts` / `LockoutMinutes` / `LoginRateLimitPerMinute` | 5 / 15 / 10 | Proteção contra força bruta |
| `ImportWorker` | `PollSeconds` / `StaleJobMinutes` | 10 / 30 | Cadência do worker de import assíncrono e recuperação de job travado |
| `Retention` | `RefreshTokenDays` / `ImportJobDays` / `AuditEventDays` / `AutoArchiveAudit` / `AuditArchiveLagDays` / `AuditArchivePath` | 30 / 90 / 0 / — / — / — | Política de ciclo de vida de dados |

---

</details>

## 🔄 Fluxos do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Fluxo de Import Assíncrono

```mermaid
sequenceDiagram
    autonumber
    participant C as 👤 Cliente
    participant API as 🌐 ImportController
    participant Q as 🗄️ ImportJob (Postgres)
    participant W as ⚙️ ImportJobWorker
    participant P as 📥 ISourceImporter

    C->>API: POST /api/import/{sourceId}/async (arquivo)
    API->>Q: INSERT ImportJob (Queued)
    API-->>C: 202 Accepted {id, status: Queued}
    loop a cada PollSeconds
        W->>Q: SELECT ... FOR UPDATE SKIP LOCKED
        Q-->>W: job reivindicado
        W->>Q: UPDATE status = Running
        W->>P: Parse(arquivo)
        P-->>W: RawImportedTransaction[]
        W->>W: Hash + deduplicação + persiste CanonicalTransaction
        W->>Q: UPDATE status = Completed (parsed, imported, duplicates)
    end
    C->>API: GET /api/import/jobs/{id}
    API-->>C: {status: Completed, totalParsed, imported, duplicates}
```

### Fluxo de Execução do Matching

```mermaid
flowchart TD
    START([POST /matching/run/companyId]) --> LOCK{Advisory lock\nlivre para a empresa?}
    LOCK -- Não --> C409([409 Conflict])
    LOCK -- Sim --> RULES[Carrega MatchingRule ativas\nordenadas por Priority]
    RULES --> DET{Regra\ndeterminística?}
    DET -- Sim --> DETMATCH[Comparação por chave\nexata / tolerância]
    DET -- Não --> FUZZY[Estratégia fuzzy\ndescrição+valor+data]
    DETMATCH --> SCORE{Score >= 0.98?}
    FUZZY --> SCORE
    SCORE -- Sim --> AUTO[MatchCandidate\nAutoApproved]
    SCORE -- Parcial --> PENDING[MatchCandidate\nPendingReview]
    SCORE -- Sem match --> DIVERGE[Divergence criada\ncom Reason]
    AUTO --> UNLOCK
    PENDING --> UNLOCK
    DIVERGE --> UNLOCK[Libera advisory lock]
    UNLOCK --> DONE([Resumo da execução retornado])

    style START fill:#1565C0,color:#fff
    style DONE fill:#2E7D32,color:#fff
    style C409 fill:#B71C1C,color:#fff
    style DIVERGE fill:#BF360C,color:#fff
```

### Fluxo de Rotação de Refresh Token

```mermaid
sequenceDiagram
    autonumber
    participant U as 👤 Usuário
    participant A as 🔐 AuthController
    participant S as ⚙️ AuthService
    participant DB as 🗄️ Tabela RefreshToken

    U->>A: POST /auth/refresh {refreshToken}
    A->>S: Refresh(refreshToken)
    S->>DB: Busca o token
    alt Token já revogado
        S->>DB: Revoga TODOS os tokens do usuário
        S-->>A: 401 — sessão comprometida
    else Token válido e ativo
        S->>DB: Revoga este token
        S->>DB: Insere novo refresh token
        S-->>A: {accessToken, refreshToken}
    end
    A-->>U: Resposta
```

### Máquina de Estados de Decisão de Divergência

```mermaid
stateDiagram-v2
    [*] --> Open: Divergence criada
    Open --> InReview: Atribuída a um usuário
    InReview --> Resolved: AcceptSuggestion / ManualMatch
    InReview --> NotReconcilable: MarkNotReconcilable
    InReview --> Open: Desatribuída / reset
    Resolved --> [*]
    NotReconcilable --> [*]
```

### Fluxo de Arquivamento de Auditoria

```mermaid
flowchart LR
    TICK([Tick diário do worker]) --> WINDOW[Calcula janela\nnow - AuditArchiveLagDays]
    WINDOW --> COPY[Copia linhas de AuditEvent\npara arquivo JSON Lines]
    COPY --> HASH[Calcula SHA-256\ndo conteúdo arquivado]
    HASH --> MARK[Marca cada evento\ncom ArchivedAtUtc]
    MARK --> PURGE{AuditEventDays > 0?}
    PURGE -- Sim --> DELETE[Apaga eventos arquivados\nmais antigos que o horizonte]
    PURGE -- Não --> KEEP[Mantém todos os eventos\npolítica padrão]

    style TICK fill:#1565C0,color:#fff
    style DELETE fill:#BF360C,color:#fff
    style KEEP fill:#2E7D32,color:#fff
```

---

</details>

## 🔐 Segurança

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Controles Implementados

| Controle | Implementação | Efeito |
|---------|---------------|--------|
| 🔐 **Autenticação JWT Bearer** | `AddJwtBearer` com validação completa (issuer, audience, lifetime, chave de assinatura) | Todo endpoint não público exige um token válido e não expirado |
| 🚫 **Chave de assinatura forte obrigatória** | `Program.cs` lança exceção na inicialização se `Jwt:SigningKey` estiver ausente ou tiver menos de 32 bytes | Elimina, por construção, deploys com segredo fraco |
| 🔁 **Rotação de refresh token com detecção de vazamento** | `AuthService.Refresh` | A reutilização de um token revogado derruba todas as sessões daquele usuário |
| 🚦 **Rate limit no login** | Limiter de janela fixa por IP remoto, 429 em excesso | Reduz ataques de credential-stuffing e enumeração de e-mail |
| 🔒 **Bloqueio de conta** | `MaxFailedLoginAttempts` / `LockoutMinutes` | Interrompe força bruta direcionada a uma única conta |
| 🏢 **Isolamento de tenant por construção** | Global query filter do EF Core chaveado pelo `CompanyId` derivado do JWT | Um chamador não consegue ver dados de outra empresa, mesmo via header forjado |
| 🧾 **Decisões atribuídas pelo servidor** | `userId` nunca aceito no corpo da requisição para decisões de aprovação | Evita personificação (impersonation) na trilha de auditoria |
| 🔑 **Hash de senha PBKDF2** | `Pbkdf2PasswordHasher` | Nenhuma senha em texto puro ou criptografada de forma reversível em repouso |
| 📝 **Trilha de auditoria imutável e verificada por hash** | Verificação de arquivo SHA-256 em `AuditService` + `AuditArchiveService` | Adulteração de um arquivo de auditoria arquivado é detectável |
| 🌐 **Redirecionamento HTTPS** | `app.UseHttpsRedirection()` | Desencoraja transporte em texto puro fora de ambientes de dev |

### Limitações de Segurança Conhecidas

> [!WARNING]
> Estas são lacunas atuais e honestas. Revise-as antes de expor a API além de uma rede interna confiável.

| Limitação | Risco | Caminho de mitigação |
|------------|------|-----------------|
| 🔓 **JWT sem lista de revogação embutida** | Um access token roubado permanece válido até expirar em 60 minutos | Introduzir um token de curta duração + deny-list no servidor, ou reduzir o tempo de vida do token |
| 🐘 **Advisory locks têm escopo de sessão** | Uma queda abrupta de conexão em meio a uma execução pode, em raros casos, deixar a execução parecendo travada brevemente | Combinar com timeout de lock / checagem de heartbeat |
| 🧪 **Provider EF `InMemory` usado nos testes** | Alguns comportamentos específicos do PostgreSQL (advisory locks, `FOR UPDATE SKIP LOCKED`) não são exercitados por todos os testes em memória | Complementar com uma suíte de testes de Postgres baseada em container para esses caminhos |
| 🌱 **Compose exige segredos locais** | A stack não contém senhas padrão versionadas e vincula as portas do host ao loopback | Copie `.env.example` para `.env`, defina valores únicos e mantenha `.env` privado |
| 📄 **Campos `ConfigJson` são strings livres** | JSON malformado em `Source.ConfigJson` ou `MatchingRule.ConfigJson` falha no momento do parse, não no momento de salvar | Adicionar validação de schema na gravação, por `SourceType`/`MatchingRuleType` |
| Limites de upload | A API nao define limite proprio por arquivo/corpo; imports assincronos copiam arquivos para staging, entao limites apenas no host/proxy podem permitir consumo excessivo de memoria ou disco (M2). | Impor limite na aplicacao antes de parsear/copiar e responder 413. |
| Escritas financeiras concorrentes | Deduplicacao por hash e decisoes de divergencia podem entrar em corrida quando requisicoes concorrentes passam pelas leituras iniciais (M5). | Adicionar unicidade (CompanyId, Hash) e transicoes condicionais em transacao. |
| 🗂️ **Arquivos de auditoria arquivados vivem no caminho de sistema de arquivos configurado** | Um volume de container efêmero para `Retention:AuditArchivePath` não arquiva nada de forma durável | A documentação já alerta sobre isso; reforçar com uma checagem na inicialização contra um mount durável |
| 🔍 **Sem criptografia em nível de campo para PII em `ApplicationUser`** | E-mail e nome são armazenados em texto claro no banco de dados | Aceitável para o escopo atual; adicionar criptografia em nível de coluna se o escopo regulatório aumentar |

---

</details>

## 🚀 Instalação & Execução

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Pré-requisitos

```bash
# SDK do .NET 8
dotnet --version        # esperado 8.x

# Docker + Docker Compose (para o caminho containerizado)
docker --version
docker compose version
```

### Build

```bash
# Restaura e compila toda a solução
dotnet build MSRFinancialEngine.slnx

# Compila um único projeto
dotnet build src/MSRFinancialEngine.Api/MSRFinancialEngine.Api.csproj
```

### Execução

**Opção 1 — tudo em containers**

```bash
# Copie .env.example para .env e preencha os três valores antes de iniciar.
cp .env.example .env
docker compose up --build
# API:     http://localhost:8080
# Swagger: http://localhost:8080/swagger
```

**Opção 2 — Postgres em container, API local**

```bash
# Defina POSTGRES_PASSWORD em .env antes de iniciar o Postgres.
cp .env.example .env
docker compose up -d postgres

# Defina estas variáveis no shell da API; use a mesma senha do banco em .env.
export ConnectionStrings__Postgres="Host=localhost;Port=5432;Database=msr_financial_engine;Username=msr_user;Password=<POSTGRES_PASSWORD>"
export Jwt__SigningKey="<valor-aleatorio-unico-com-pelo-menos-32-bytes>"
export SEED_ADMIN_PASSWORD="<senha-admin-forte-e-unica>"
export SeedAdmin__Password="$SEED_ADMIN_PASSWORD"

dotnet run --project src/MSRFinancialEngine.Api
```

As migrations são aplicadas automaticamente na inicialização (`db.Database.Migrate()` em `Program.cs`). Na primeiríssima execução, se nenhum usuário existir, um `Admin` é criado a partir de `SeedAdmin:Email` / `SeedAdmin:Password`, marcado com `mustChangePassword: true`.

As portas do Compose ficam vinculadas a `127.0.0.1`. Veja a [configuração local de segredos](docs/security.md) antes de iniciar a stack.

### Primeiro Login

```bash
BASE=http://localhost:8080/api

TOKEN=$(curl -s -X POST $BASE/auth/login -H "Content-Type: application/json" \
  -d "{\"email\":\"admin@msrfinancialengine.local\",\"password\":\"$SEED_ADMIN_PASSWORD\"}" | jq -r .accessToken)

curl $BASE/transactions -H "Authorization: Bearer $TOKEN"
```

### Alvos do Dotnet

| Comando | Finalidade |
|---------|---------|
| `dotnet build MSRFinancialEngine.slnx` | Compila todos os projetos da solução |
| `dotnet run --project src/MSRFinancialEngine.Api` | Roda a API localmente |
| `dotnet test` | Roda toda a suíte xUnit |
| `dotnet ef migrations add <Name> -p src/MSRFinancialEngine.Infrastructure -s src/MSRFinancialEngine.Api` | Adiciona uma nova migration do EF Core |
| `docker compose up --build` | Compila e roda Postgres + API em containers |
| `docker compose up -d postgres` | Inicia somente o banco de dados |

### Configuração de Build

| Configuração | Valor | Declarado em |
|---------|-------|-------------|
| `TargetFramework` | `net8.0` | todo `.csproj` |
| `Nullable` / `ImplicitUsings` | `enable` | todo `.csproj` |
| Imagem Docker (API) | multi-stage, `src/MSRFinancialEngine.Api/Dockerfile` | `docker-compose.yml` |
| Imagem do Postgres | `postgres:16-alpine` | `docker-compose.yml` |
| `ASPNETCORE_URLS` (container) | `http://+:8080` | `docker-compose.yml` |
| `InternalsVisibleTo` | `MSRFinancialEngine.Tests` | `MSRFinancialEngine.Api.csproj` |

---

</details>

## 🧪 Testes Automatizados

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Arquitetura de Testes

```mermaid
flowchart TB
    subgraph UNIT["🧪 Testes Unitários"]
        M["Matching/*\nAmountComparer · StringSimilarity\nDeterministic · Fuzzy strategies"]
        IMP["Import/*\nCsv · Ofx · Mt940 · ErpJson · NfeXml"]
        CUR["Currency/*\nCurrencyConversionServiceTests"]
    end
    subgraph INTEG["🔗 Testes de Integração"]
        API["Api/*\nApiTestFactory (WebApplicationFactory)\nAuthentication · Sessions · RateLimit"]
        MULTI["MultiCompany/*\nCompanyIsolationTests"]
        WF["Workflow/*\nApprovalWorkflowServiceTests"]
        AUD["Audit/*, Reports/*, Retention/*"]
    end
    subgraph RUNNER["⚙️ Execução"]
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

### Visão Geral da Suíte de Testes

| Diretório | Foco | Arquivos de exemplo |
|-----------|-------|----------------|
| `tests/.../Api/` | Integração em nível HTTP | `AuthenticationTests`, `ChangePasswordTests`, `LoginRateLimitTests`, `TokenRotationChainTests`, `SessionLifecycleTests`, `UserManagementTests` |
| `tests/.../Matching/` | Algoritmos de matching e concorrência | `DeterministicMatchingStrategyTests`, `FuzzyMatchingStrategyTests`, `MatchingConcurrencyTests`, `CrossCurrencyMatchingTests` |
| `tests/.../Import/` | Corretude do parser por formato | `CsvBankStatementImporterTests`, `OfxBankStatementImporterTests`, `Mt940BankStatementImporterTests`, `NfeXmlImporterTests`, `ErpJsonImporterTests` |
| `tests/.../Workflow/` | Decisões de aprovação e limites | `ApprovalWorkflowServiceTests`, `ApprovalAuthorizationTests` |
| `tests/.../Audit/` | Corretude de arquivamento | `AuditArchiveServiceTests`, `ScheduledArchivingTests` |
| `tests/.../MultiCompany/` | Isolamento de tenant | `CompanyIsolationTests` |
| `tests/.../Currency/`, `Reports/`, `Retention/` | Conversão, relatórios, política de purga | `CurrencyConversionServiceTests`, `ReportServiceTests`, `RetentionServiceTests` |

38 arquivos-fonte C# de teste no total, entre suites unitarias e de integracao.

### Executando os Testes

```bash
# Suíte completa
dotnet test

# Um único projeto
dotnet test tests/MSRFinancialEngine.Tests/MSRFinancialEngine.Tests.csproj

# Filtrar por trait ou nome
dotnet test --filter "FullyQualifiedName~Matching"
```

### Checklist de Aceitação Manual

| # | Cenário | Resultado esperado |
|---|----------|-----------------|
| 1 | `docker compose up --build` | API saudável em `:8080/health`, Swagger acessível |
| 2 | Login com o admin criado (seed) | `accessToken` + `refreshToken` retornados, `mustChangePassword: true` |
| 3 | Alterar senha | Senha antiga rejeitada no próximo login, outras sessões encerradas |
| 4 | Importar o mesmo CSV duas vezes em sequencia | Segundo import reporta `duplicates` igual à quantidade de linhas |
| 5 | Rodar o matching duas vezes concorrentemente para a mesma empresa | Segunda chamada retorna 409 |
| 6 | Criar uma divergência, atribuir, decidir `ManualMatch` | Divergência transita para `Resolved` |
| 7 | Approver excede o `ApprovalLimitAmount` | 403 com mensagem explicativa |
| 8 | Acesso entre empresas via `X-Company-Id` como não admin | Ignorado; apenas dados da própria empresa |
| 9 | Arquivar um período de auditoria, depois verificar | A verificação confirma que o hash armazenado bate |
| 10 | Desativar um usuário | Suas sessões ativas param de funcionar imediatamente |

---

</details>

## 📊 Métricas & Monitoramento

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Métricas do Código-Fonte

| Métrica | Valor |
|--------|-------|
| Projetos da solução | 5 (`Domain`, `Application`, `Infrastructure`, `Api`, `Tests`) |
| Arquivos `.cs` de código (`src/`) | 102 (incluindo migrations) |
| Arquivos `.cs` de teste | 38 |
| Controllers da API | 12 |
| Entidades de domínio | 14 |
| Enums de domínio | 7 |
| Implementações de `ISourceImporter` | 5 |
| Implementações de `IMatchingStrategy` | 2 |
| Migrations do EF Core | 8 |
| Background workers | 2 (`ImportJobWorker`, `RetentionWorker`) |

### Sinais em Tempo de Execução (via `EngineMetrics` / `Meter("MSRFinancialEngine")`)

| Métrica | O que indica |
|--------|--------------------|
| `msr.transactions.imported` | Volume normalizado por empresa |
| `msr.transactions.auto_reconciled` | Trabalho que o motor poupou da equipe |
| `msr.divergences.created` | Tamanho da fila de revisão manual sendo gerada |
| `msr.decisions.recorded` | Decisões manuais, por tipo |
| `msr.exchange_rates.missing` | Taxas de câmbio ausentes bloqueando matches entre moedas |
| `msr.matching.duration` | Duração das execuções do motor de matching |

> [!NOTE]
> `OpenTelemetry.Exporter.OpenTelemetryProtocol` e `OpenTelemetry.Api` deliberadamente **não** são dependências: toda versão publicada carrega advisories conhecidos ([GHSA-4625-4j76-fww9](https://github.com/advisories/GHSA-4625-4j76-fww9), [GHSA-g94r-2vxg-569j](https://github.com/advisories/GHSA-g94r-2vxg-569j)). As métricas continuam coletáveis via a API padrão `Meter` do .NET, usando um OpenTelemetry Collector fora de processo ou um `MeterListener` customizado.

### Comandos de Diagnóstico Úteis

```bash
# Health check (conectividade da app + Postgres)
curl -s http://localhost:8080/health

# Rastrear uma única requisição ponta a ponta
curl -D - $BASE/transactions -H "Authorization: Bearer $TOKEN" \
  -H "X-Correlation-Id: request-12345"

# Inspecionar o Postgres diretamente (via o container do compose)
docker exec -it msr-financial-engine-postgres psql -U msr_user -d msr_financial_engine \
  -c "SELECT status, count(*) FROM \"ImportJobs\" GROUP BY status;"

# Acompanhar os logs do container da API
docker logs -f msr-financial-engine-api
```

### Códigos de Resultado / Status Padronizados

| Código | Significado | Onde |
|------|---------|-------|
| `200 OK` | Leitura/atualização bem-sucedida | Maioria dos `GET`/`PUT` |
| `201 Created` | Recurso criado | `POST /companies`, `/sources`, `/users`, ... |
| `202 Accepted` | Job de import assíncrono enfileirado | `POST /import/{sourceId}/async` |
| `400 Bad Request` | Falha de validação | Formato do `ExceptionHandlingMiddleware` |
| `401 Unauthorized` | Token ausente/inválido/expirado, ou refresh token vazado | Middleware JWT, `AuthService` |
| `403 Forbidden` | Violação de papel/limite de aprovação/tenant | `ApprovalWorkflowService`, controllers |
| `409 Conflict` | Execução de matching concorrente para a mesma empresa | `PostgresMatchingRunGuard` |
| `429 Too Many Requests` | Rate limit de login excedido | Política "login" do `AddRateLimiter` |

---

</details>

## ⚠️ Limitações Conhecidas

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

> [!IMPORTANT]
> Este é um motor de reconciliação real e funcional, mas várias decisões de hardening para produção são deliberadamente adiadas e documentadas, em vez de silenciosamente ignoradas.

| Categoria | Questão | Status |
|----------|-------|--------|
| 📊 **Observabilidade** | Nenhum exportador OpenTelemetry embutido, por escolha deliberada (CVEs conhecidas a montante) | ➕ Intencional — coletar via collector externo / `MeterListener` |
| 🔓 **Revogação de token** | Nenhuma deny-list no servidor para access tokens; apenas refresh tokens são revogáveis | ⚠️ Aberto — mitigado por um tempo de vida curto de 60 minutos para o access token |
| 📄 **Validação de configuração** | Campos `ConfigJson` são livres; JSON malformado falha no primeiro uso, não ao salvar | ⚠️ Aberto — adicionar validação de schema por `SourceType`/`MatchingRuleType` |
| 🗂️ **Durabilidade do arquivamento** | `Retention:AuditArchivePath` precisa ser um volume durável; nada impede apontá-lo para armazenamento efêmero | ⚠️ Aberto — adicionar uma checagem na inicialização |
| 🧪 **Isolamento de testes** | Algumas suítes usam `EfCore.InMemory`, que não exercita comportamento específico do PostgreSQL (advisory locks, `SKIP LOCKED`) | ⚠️ Aberto — estender com uma trilha de testes de Postgres containerizado |
| 🔐 **Criptografia de PII** | E-mail/nome do usuário armazenados em texto claro | ⚠️ Aberto — criptografia em nível de coluna se o escopo regulatório crescer |
| Segredos locais | O Compose exige `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY` e `SEED_ADMIN_PASSWORD` locais; nenhum segredo padrao foi versionado. | Mantenha `.env` privado e use valores unicos no deploy. |
| 🧾 **Tecnologia de fila** | `docs/architecture.md` ainda lista uma decisão de message queue (Channels vs. RabbitMQ vs. Azure Service Bus) como em aberto | ✅ Corrigido — resolvido no código via a fila baseada em tabela do Postgres (`FOR UPDATE SKIP LOCKED`) |
| 🌍 **Localização** | As mensagens da API e o documento de arquitetura estão primariamente em português | ➕ Intencional — domínio e público inicial são brasileiros |
| 🧮 **Profundidade de relatórios** | `ReportService` cobre taxa de reconciliação, aging e decisões, ainda sem analytics de tendência/previsão | ⬜ Planejado |

> [!TIP]
> O próximo passo de maior valor é adicionar revogação de access token (uma deny-list de curta duração chaveada por `jti`), já que isso fecha a única lacuna de autenticação ainda não coberta pela rotação de refresh token e pela detecção de vazamento.

</details>

---

<div align="center">

---

### 💹 MSR Financial Engine

*Reconcilie tudo, confie na trilha de auditoria.*

[![.NET 8](https://img.shields.io/badge/Built%20with-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/Data-PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Multi-tenant](https://img.shields.io/badge/Design-Multi--tenant-6A1B9A?style=flat-square)]()
[![Auditable](https://img.shields.io/badge/Trail-Hash-Verifiable%20Audit%20Archives-2E7D32?style=flat-square)]()

<br/>

```
"Uma reconciliação que você não consegue auditar é apenas um chute com passos extras.
 Case o que você pode provar, e encaminhe o resto para um humano."
```

</div>
