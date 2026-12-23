# Finance Tracker — Project Plan

## What This Is

A personal finance tracker, similar in spirit to Mint or YNAB but self-built
and intentionally scoped to teach specific technologies.

- Add transactions manually or via bulk CSV import
- Transactions get auto-categorized (rules + AI for ambiguous cases)
- Set monthly budgets per category, track actual vs. budget
- Dashboard: balances, recent transactions, budget status
- AI-generated plain-language spending insights ("You spent 28% more on
  dining out this month than your 3-month average")

## Core Use Cases

**Commands:** CreateAccount, AddTransaction, UpdateTransaction,
DeleteTransaction, CreateBudget, UpdateBudget, CategorizeTransaction,
CreateCategory, CreateCategorizationRule, StartImport and ProcessImportJob
(asynchronous CSV import, Phase 5 -- replaced the synchronous
ImportTransactionsFromCsv), SuggestCategoryForTransaction (AI
categorization, Phase 5)

**Queries:** GetTransactions (filtered/paged), GetSpendingSummary,
GetBudgetStatus, GetAccountBalance, GetSpendingInsights (Phase 4),
GetImportJob (Phase 5), ListAccounts and ListCategories (Phase 9, for the
frontend)

## Tech Stack

| Concern | Choice | Why |
|---|---|---|
| Backend | .NET 10, Clean Architecture, CQRS (MediatR) | Industry-standard, testable |
| Database | PostgreSQL + EF Core | See `docs/adr/0001-postgresql-over-mssql.md` |
| Messaging | RabbitMQ (raw `RabbitMQ.Client`) + transactional outbox | Decouple AI calls and imports from the request path; see ADRs 0011-0013 |
| AI | Groq free tier (Ollama possible later) | No subscription cost |
| Testing | xUnit, FluentAssertions, NSubstitute, Testcontainers | |
| Containers | Docker, Kubernetes (Minikube locally; plain manifests + Kustomize) | See ADRs 0019-0021 |
| Deployment | Oracle Cloud free VM (persistent); AWS and Azure (timeboxed learning sprints) | Oracle hosts the always-on demo; AWS was deployed within free credit; Azure was prepared in Bicep but not deployed (ADR 0042). Compared in `docs/cloud-comparison.md` |
| Observability | OpenTelemetry (traces, metrics, logs); Aspire Dashboard locally | Vendor-neutral; see ADRs 0037-0038 |
| CI/CD | GitHub Actions; images published to GitHub Container Registry | Build, test, image build and manifest validation on every PR; images pushed from `master`; see ADR 0022 |
| Frontend | Angular (later phase) | |

## Architecture

Clean Architecture, dependency rule points inward:

`API → Application → Domain` and `Infrastructure → Application → Domain`

- **Domain** — entities, value objects, business rules. No dependencies.
- **Application** — use cases (commands/queries via MediatR), interfaces for
  everything external (repositories, AI service, event publisher).
- **Infrastructure** — EF Core/Postgres, transactional outbox, RabbitMQ
  publisher/consumer plumbing, AI client. Implements Application's
  interfaces.
- **API** — controllers, wires everything via DI.
- **Worker** — second entry point with no HTTP: relays outbox events to
  RabbitMQ and runs the message consumers. The two roles can run in
  separate processes, so consumers scale while exactly one relay runs
  (ADR 0018).

## Roadmap

- [x] **Phase 1** — Domain & Application core (entities, use cases, unit tests)
- [x] **Phase 2** — Infrastructure & API (EF Core, Postgres, Testcontainers, Scalar/OpenAPI)
- [x] **Phase 3** — Dockerize (Dockerfile, docker-compose)
- [x] **Phase 4** — AI feature, synchronous first version
- [x] **Phase 5** — Async processing via RabbitMQ (AI categorization + CSV import, transactional outbox)
- [x] **Phase 6** — Kubernetes locally (Minikube: API ×2, migrations Job, Worker split into relay + scalable consumers, RabbitMQ, Postgres)
- [x] **Phase 7** — CI/CD via GitHub Actions (tests with a report, API/Worker images built on every PR and published to GHCR from `master`, Kubernetes manifests validated, `master` protected by required checks)
- [x] **Phase 8** — Deploy: Oracle free VM (persistent, deployed from GitHub Actions), AWS sprint (ECS Fargate, RDS, CloudFront, CDK; deployed), Azure sprint (Container Apps, Bicep, keyless CI; prepared, not deployed: the free account was refused), plus sign-in, per-user data and OpenTelemetry
- [ ] **Phase 9** — Angular frontend

## Constraints

- No paid subscriptions — free tiers / local tooling only
- Every use case gets a unit test before moving on
- Each significant architectural choice gets an ADR in `docs/adr/`
