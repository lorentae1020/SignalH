# Domain model

## Modelling rule

Model facts separately from interpretations. A monitor is intent/configuration; a run is one execution and its evidence. Later, snapshots and changes will interpret successful run evidence, while incidents will represent an operational lifecycle.

## First-slice concepts

### Monitor

An aggregate containing the configuration needed to perform a check.

Suggested fields:

- `Id`
- `Name`
- `TargetUri`
- `TimeoutSeconds`
- `IsEnabled`
- `CreatedAt`
- `UpdatedAt`

First-slice invariants:

- name is required and length-bounded;
- target is an absolute `https` URI;
- target passes the outbound-request policy;
- timeout lies within a conservative system-defined range;
- only `GET` is supported, so a method field is unnecessary until a second method exists.

### MonitorRun

An immutable record of one execution attempt. It belongs to exactly one monitor.

Suggested fields:

- `Id`
- `MonitorId`
- `StartedAt`
- `CompletedAt`
- `DurationMilliseconds`
- `Outcome`
- `FailureClassification`
- `StatusCode` (nullable)
- `ContentType` (nullable)
- `ResponseSizeBytes` (nullable or explicitly partial)
- `BodySha256` (nullable unless the full body was read)
- `BodyPreview` (nullable, bounded)
- `BodyWasTruncated`
- `FailureDetail` (sanitised and bounded)

`Outcome` answers whether SignalH completed the required observation. It must not be inferred only from HTTP status: receiving and fully capturing a `503` is a completed HTTP exchange but an unhealthy target result. A useful initial model is:

- `Completed`: a complete response was received and captured according to policy;
- `Failed`: no usable response was obtained because execution failed.

The status code remains the fact needed to judge target health. Expected-status assertions can be introduced later without rewriting history.

Initial failure classifications should be few and mutually exclusive:

- `Timeout`
- `DnsFailure`
- `TlsFailure`
- `ConnectionFailure`
- `ResponseTooLarge`
- `IncompleteResponse`
- `Cancelled`
- `Unexpected`

Do not persist raw exception text or stack traces as domain evidence. Log them with correlation, then store a stable classification and sanitised detail.

## Important execution decision

Hash only bytes that were actually read. Record `BodySha256` only when the full response body was captured. If SignalH aborts an oversized or incomplete response, do not label a partial hash as the body hash. Preserve any status code and headers already received, but record `ResponseTooLarge` or `IncompleteResponse` and mark the body as truncated.

Use .NET `Guid` values for entity identifiers and PostgreSQL `uuid` columns. This uses platform-native types and avoids introducing an identifier library before ordering requirements justify one.

Use a monotonic timer for duration and UTC timestamps for ordering/audit. Inject a clock abstraction where business time is tested; do not fake the monotonic stopwatch merely to make unit tests easy.

## Later concepts—not first-slice tables

- `Workspace`: tenant boundary.
- `Snapshot`: retained, comparison-ready representation derived from a successful run.
- `Change`: deterministic comparison between snapshots.
- `Incident`: attention-requiring state spanning failure and recovery.
- `WebhookInbox`: inbound endpoint configuration.
- `WebhookEvent`: immutable inbound evidence.
- `DeliveryAttempt`: one outbound replay attempt.
- `SignalEvent`: timeline projection, not necessarily the universal base class for all entities.

Avoid a single generic `Event` table early. Similar display on a timeline does not imply identical lifecycle, retention, or invariants.
