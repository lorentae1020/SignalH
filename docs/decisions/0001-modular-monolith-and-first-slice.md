# ADR-0001: Modular monolith and a synchronous first slice

- Status: Accepted
- Date: 2026-08-15

## Context

SignalH may eventually poll multiple source types, receive webhooks, detect changes, manage incidents, replay deliveries, and explain deterministic evidence. Building all of those concerns now would obscure the core HTTP and persistence lessons and create boundaries without observed pressure.

The first useful behaviour is a manually triggered `GET` monitor against an approved Open-Meteo endpoint with bounded, durable run evidence.

## Decision

Build SignalH as a modular monolith with one ASP.NET Core API process and one PostgreSQL database.

Use separate Domain, Application, Infrastructure, and API projects to make dependency direction explicit. Organise use cases by feature. Keep modules in-process and do not introduce messaging or independent deployment.

For the first slice:

- execute a run synchronously from `POST /api/monitors/{monitorId}/runs`;
- store `Monitor` configuration separately from immutable `MonitorRun` evidence;
- support only HTTPS `GET` requests to an explicit host allowlist;
- disable redirects and bound timeout, bytes read, preview size, stored details, and history page size;
- return the completed run representation when execution finishes;
- exclude scheduling, retries, snapshots, incidents, webhooks, UI, and AI.

## Consequences

Positive:

- one request can be followed end to end while learning HTTP, cancellation, EF Core, PostgreSQL, and API contracts;
- module boundaries can evolve from real use cases;
- tests can cover actual database and HTTP behaviour without distributed infrastructure;
- deployment and local debugging remain simple.

Costs and limitations:

- the API request remains open during the external call;
- a process crash can leave an attempted run without a terminal record unless the design explicitly handles it;
- this execution model is unsuitable for schedules, long-running checks, and retries;
- the initial allowlist prevents general customer-configured monitoring.

These limitations are accepted for the learning slice. Durable background execution requires a later ADR once scheduling or reliability requirements justify it.

## Revisit triggers

Revisit this decision when any of the following becomes a committed requirement:

- scheduled or retryable execution;
- run duration incompatible with request timeouts;
- multiple API instances needing coordinated work;
- webhook replay or another at-least-once workflow;
- a demonstrated need to deploy or scale a module independently.

Those triggers justify a background worker or durable job mechanism; they do not automatically justify microservices or an external broker.
