# Product boundaries

## Product statement

SignalH helps developers understand changes and failures in external HTTP integrations. It preserves deterministic evidence first; explanations and automation are derived from that evidence later.

Its two long-term input modes are:

- polling public APIs and explicitly approved webpages;
- receiving authenticated or unguessable webhook deliveries.

The shared product is the evidence trail, change intelligence, and operational history—not a collection of unrelated integrations.

## Initial user and promise

The initial user is the developer building SignalH. The first credible promise is:

> Configure one approved public HTTP endpoint, run a check manually, and inspect a bounded, durable record of what happened.

This is not yet an uptime service, scheduler, incident manager, or schema-change detector.

## First vertical slice

### In scope

- A generic HTTP `GET` monitor.
- An Open-Meteo URL as the first real target.
- Persisted monitor configuration: name, absolute HTTPS URL, enabled state, and timeout.
- Manual execution through the SignalH API.
- A persisted run record containing:
  - start and completion timestamps;
  - HTTP status code when a response exists;
  - duration;
  - media/content type when supplied;
  - response byte count, bounded by the capture policy;
  - SHA-256 body hash for a fully consumed response;
  - a bounded body preview;
  - outcome and failure classification.
- Run-history retrieval with deterministic ordering and a hard page-size limit.
- Problem Details responses for SignalH API errors.
- PostgreSQL persistence through EF Core.
- Automated tests and CI.

### Explicitly out of scope

- Scheduling, retries, queues, or a worker process.
- Authentication, users, workspaces, and multi-tenancy.
- Arbitrary methods, request bodies, custom headers, or secrets.
- Redirect following.
- Private or authenticated targets.
- Snapshots, diffs, changes, incidents, recovery, and notifications.
- Webhooks and replay.
- React UI; the API and its OpenAPI document are the first client.
- AI features.
- Deployment to Azure.

These are sequenced out, not rejected permanently.

## First-slice acceptance examples

1. A valid Open-Meteo monitor can be created and retrieved.
2. Running it creates exactly one terminal run record even when the target fails.
3. A normal JSON response records status, timing, media type, bounded size/evidence, and a SHA-256 hash.
4. A timeout records a failure classification without inventing an HTTP status.
5. An unsupported URL is rejected before any outbound request is made.
6. History returns newest runs first and never returns an unbounded collection.
7. A response larger than the configured limit cannot cause unbounded memory or database growth.

## Product vocabulary

Use **SignalH** as the product name. **SignalDock** is a retired working name and should not appear in new code or documentation.

