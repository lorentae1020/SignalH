# AGENTS.md

Instructions for AI coding agents working in this repository.

## Project

SignalH is an API and webhook change-intelligence platform: it monitors public
APIs, records evidence from each check, and detects meaningful changes.
It is also a learning project. The owner is learning backend and integration
engineering, so understanding each change matters as much as shipping it.

Stack: .NET 10 (C#, ASP.NET Core), PostgreSQL 18 via Docker Compose, xUnit,
GitHub Actions.

## Commands

Run from the repository root.

- Restore: `dotnet restore SignalH.slnx`
- Format check (CI fails on this): `dotnet format SignalH.slnx --verify-no-changes`
- Build: `dotnet build SignalH.slnx --configuration Release`
- Test: `dotnet test SignalH.slnx --configuration Release`
- Start local PostgreSQL: `docker compose up -d --wait`
- Stop local PostgreSQL (keeps data): `docker compose stop`

Before saying a change is done, run the format check, build and tests, and
report the results.

## Architecture

Modular monolith (see `docs/decisions/0001-modular-monolith-and-first-slice.md`;
microservices are deliberately out of scope). Four production projects under `src/`:

- `SignalH.Domain`: entities, value objects and business rules. References no
  other project and no framework (no ASP.NET Core, EF Core or HttpClient).
- `SignalH.Application`: use cases and the interfaces they need. References
  Domain only.
- `SignalH.Infrastructure`: EF Core and PostgreSQL, outbound HTTP, other
  adapters. References Application and Domain.
- `SignalH.Api`: HTTP endpoints, request/response DTOs, startup and dependency
  registration. References Application and Infrastructure. Endpoints call
  Application use cases, never EF Core directly.

Tests live under `tests/`: one project per layer plus `SignalH.IntegrationTests`.

## Vocabulary

- The product is **SignalH**. "SignalDock" is a retired name; never use it.
- `Monitor` is configuration (what to check). `MonitorRun` is immutable
  evidence from one check. Editing a Monitor never changes past runs.
- A run's outcome is `Completed` or `Failed`. `Completed` means SignalH captured
  the response according to policy, so a fully captured 404, 500 or 503 is
  `Completed`. Target health is a separate concern. Never use `Succeeded`.
- An HTTP error status is evidence, not a transport failure. Failure
  classifications: `Timeout`, `DnsFailure`, `TlsFailure`, `ConnectionFailure`,
  `ResponseTooLarge`, `IncompleteResponse`, `Cancelled`, `Unexpected`.
- `BodySha256` is stored only for a complete body. Never label a partial hash
  as the body hash.

Details: `docs/domain-model.md`.

## How to work here

1. **Plan first.** Before editing any file, describe the change: which files,
   what changes and why. Wait for the owner's explicit go-ahead.
2. **Small changes.** One behaviour per change. Afterwards, list every file
   you changed and explain each change in plain language.
3. **Explain new concepts.** Briefly define any term a beginner may not know
   (for example dependency injection, DTO, migration) the first time it appears.
4. **The owner runs Git.** Never commit, push, merge or switch branches. You may
   run read-only Git commands (`git status`, `git diff`, `git log`).
5. **No new or upgraded packages without asking.** Explain why a package is
   needed before adding it.
6. **Branch workflow.** Every change reaches `main` through a feature branch,
   a pull request and green CI.

## Human-only areas

The owner writes these by hand to build understanding. Do not write their
implementation. Explain, give hints, write tests, or review the owner's code
instead. If the owner asks you to write one, remind them it is on this list
and ask them to confirm.

- Domain rules and validation in `SignalH.Domain`
- Response streaming, byte counting and SHA-256 hashing
- Webhook signature verification

## Safety rules

- Never commit secrets, tokens or real credentials. The dev-only credentials
  in `compose.yaml` are the only exception.
- Use only public APIs, public specifications and public data. Never add client
  data, client specifications or confidential material.
- Outbound requests: HTTPS only, allowlisted hosts only, no automatic
  redirects, bounded time and body size. Validate URLs when saved and again
  when executed (SSRF protection). See `docs/threat-model.md`.
- Never trust `Content-Length`; enforce size limits while reading.
- Don't change global Git, .NET or Docker configuration on the owner's machine.
- Don't run commands that delete data, such as `docker compose down -v`,
  without asking.

## Further reading

- `docs/product-boundaries.md`: what's in and out of scope
- `docs/domain-model.md`: entities and rules
- `docs/engineering-strategy.md`: testing and coding approach
- `docs/threat-model.md`: security assumptions
- `docs/decisions/`: architecture decision records (ADRs)
