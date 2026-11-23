# Repository and testing strategy

## Proposed repository shape

```text
SignalH.slnx
src/
  SignalH.Api/                 # HTTP composition root and endpoints
  SignalH.Application/         # use cases and ports
  SignalH.Domain/              # entities, value objects, invariants
  SignalH.Infrastructure/      # EF Core, PostgreSQL, HTTP implementation
tests/
  SignalH.Domain.Tests/
  SignalH.Application.Tests/
  SignalH.IntegrationTests/
docs/
  decisions/
frontend/                      # add only when a UI slice is chosen
compose.yaml                   # PostgreSQL for local development
```

This is one deployable API and one database. Project boundaries provide dependency direction, not distributed-system boundaries:

```text
Api -> Application -> Domain
Api -> Infrastructure -> Application/Domain
```

The domain must not reference ASP.NET Core, EF Core, or `HttpClient`. Avoid a generic repository abstraction: use case-oriented interfaces only where a boundary is useful, and let Infrastructure implement them.

Organise Application and API code by feature (`Monitors/Create`, `Monitors/Run`, `Monitors/GetRuns`) rather than by technical folders containing every controller, service, and DTO.

## Testing portfolio

### Domain tests

Fast tests for invariants and value semantics:

- URI and timeout rules;
- state/outcome consistency;
- bounded values and enum behaviour.

Do not test property getters or framework behaviour.

### Application tests

Test use-case orchestration with narrow fakes:

- disabled monitor cannot be run;
- each attempt produces one terminal record;
- exception categories map to stable failure classifications;
- cancellation is distinguished from timeout where the caller cancelled.

Avoid mocking `HttpClient`. Place outbound execution behind a focused port or test a real `HttpClient` with a controlled handler.

### Integration tests

Use the real ASP.NET Core host and PostgreSQL (prefer an ephemeral container) to verify:

- request/response contracts and Problem Details;
- EF mappings, constraints, migrations, and ordering;
- transaction behaviour around creation of a run;
- outbound HTTP behaviour against a local controllable test server;
- body limits, streaming, timeout, content type, hash, and redirects.

Do not make automated tests depend on live Open-Meteo. Keep one explicitly invoked smoke test for the real integration; deterministic CI tests use a local HTTP server.

### Architecture tests

A small dependency test can enforce that Domain references neither Infrastructure nor web frameworks. Add more rules only after a real regression demonstrates their value.

### End-to-end tests

None in slice one because there is no browser UI. Add a very small browser suite with the first React workflow.

## CI gates for the first slice

- restore;
- build with warnings treated as errors for owned code;
- formatting verification;
- unit tests;
- integration tests with PostgreSQL;
- migration application to an empty database.

Coverage is diagnostic, not a target. Critical outbound-policy and bounded-capture branches should be exercised explicitly.

## Learning checkpoints before coding

Before implementing the monitor use cases, decide and explain:

1. Why a run and a monitor have different lifecycles.
2. Whether HTTP `500` means transport failure or captured target evidence.
3. How the body-size limit affects hashing and `Content-Length` trust.
4. Where URL safety policy belongs and why validation must also occur at execution time.
5. Which tests require real PostgreSQL or HTTP semantics rather than mocks.
