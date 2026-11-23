# Threat assumptions

## Scope and assets

The first slice has no public users, authentication, secrets, or webhooks, but it already performs server-side requests to configured URLs. The main assets are:

- host and cloud network reachability;
- database availability and bounded storage;
- integrity of monitor/run history;
- service availability;
- logs that do not leak response data or infrastructure details.

## Trust boundaries

```text
API caller -> SignalH API -> PostgreSQL
                       -> DNS/TCP/TLS -> external target
```

Monitor configuration and every external response are untrusted. Open-Meteo is the approved demonstration target, not a universally trusted dependency.

## First-slice threats and controls

### SSRF and redirect pivoting

Threat: a configured hostname resolves to loopback, private, link-local, multicast, or cloud metadata infrastructure; or a safe-looking endpoint redirects there.

Initial controls:

- allow only `https`;
- start with an explicit host allowlist containing Open-Meteo;
- disable automatic redirects;
- reject URI user-info and non-approved ports;
- resolve and validate all destination addresses at execution time, not only creation time;
- treat DNS rebinding and connection-address validation as a required hardening milestone before arbitrary public hosts.

An allowlist is intentionally restrictive while the networking implementation is learned. String checks alone are not an adequate general SSRF defence.

### Resource exhaustion

Threat: slow, infinite, compressed, or extremely large responses consume sockets, memory, CPU, or database space.

Controls:

- short configurable timeout bounded by system limits;
- stream response data rather than buffering without limit;
- hard maximum captured/read bytes;
- bounded preview and failure detail;
- conservative decompression policy and limits;
- bounded history API pages;
- database column limits and retention policy before scheduling is introduced.

Do not trust `Content-Length`; it may be absent or false. It can permit an early rejection, but the streaming limit remains authoritative.

### Information disclosure

Threat: response bodies, query values, exception messages, or DNS/network details leak through logs or API responses.

Controls:

- no custom secrets or headers in slice one;
- avoid logging bodies and full query strings;
- persist only bounded evidence;
- map exceptions to stable public classifications;
- keep diagnostic exception details in protected structured logs;
- define redaction before authenticated monitors exist.

### Integrity and ambiguity

Threat: partial bodies are presented as complete, timing is misleading, or concurrent requests create ambiguous runs.

Controls:

- explicit truncation/completeness flags;
- no full-body hash for partial content;
- server-generated identifiers and timestamps;
- database constraints for valid field combinations;
- one immutable terminal record per execution attempt;
- correlation identifiers in logs.

### Abuse of the run endpoint

Threat: repeated manual runs amplify traffic against a third party and exhaust SignalH.

Controls for local slice one:

- the service is not internet-exposed;
- prevent overlapping runs for the same monitor or enforce a small global concurrency limit;
- add authenticated per-workspace rate limits before multi-user exposure.

## Assumptions that must expire

- Local-only access is temporary, not an authentication strategy.
- An Open-Meteo-only host allowlist is temporary, not general SSRF protection.
- Inline body previews are temporary evidence storage, not an unlimited archive.
- A single process is acceptable only before durable scheduling exists.

Review this model when adding arbitrary hosts, deployment, authentication, scheduling, webhooks, or secrets.

