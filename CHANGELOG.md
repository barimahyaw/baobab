# Changelog

All notable changes to Baobab.SharedKernel are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.1] - 2026-12-23

### Security
- Updated dependencies with published advisories, all denial of service:
  `Microsoft.AspNetCore.Identity.EntityFrameworkCore` and the other
  `Microsoft.*` 10.0 packages to 10.0.16 (GHSA-47j5-f64q-w7xc),
  `Microsoft.AspNetCore.Mvc.Core`, `Http` and `Http.Abstractions` to 2.3.15
  (GHSA-c35g-x539-955v; brings `WebUtilities` past GHSA-6527-9fp8-r4x6), and
  `Microsoft.Bcl.Cryptography` to 10.0.16 (GHSA-jhxf-6qff-p2jg), which
  Infrastructure now references directly because `Microsoft.IdentityModel.Tokens`
  still asks for 10.0.2.

## [2.0.0] - 2026-10-04

### Fixed
- **Breaking** — `Entity` equality no longer overflows the stack. `Entity` now
  owns a `Guid Id` (`protected init`, set via the new `Entity(Guid id)`
  constructor), and two entities are equal when they share a type and a
  non-empty `Id`; transient entities (`Guid.Empty`) are only equal to
  themselves. Remove any `Id` property your entities declare themselves.
- **Breaking** — `EntityExtra` audit fields (`CreatedUserId`, `CreatedAtUtc`,
  `LastModifiedUserId`, `LastModifiedAtUtc`, `IsActive`) now have private
  setters, so callers can no longer overwrite the audit trail. `AuditableContext`
  writes them through EF Core; use the new `Activate()`/`Deactivate()` methods
  to toggle `IsActive`. `EntityExtra` and `AggregateRoot` gained `(Guid id)`
  constructors.
- `PhoneNumber` accepts any 1-3 digit E.164 country calling code, with or
  without a leading `+` (previously only the exact 4-character string `+233`).
  `Create` normalises the code to `+<digits>`, and `CountryCode` now takes part
  in equality. Removed a no-op leading-digit check and fixed the "too short or
  too long" error message, which printed the minimum length twice.
- `ValidationPipelineBehavior` runs validators with `ValidateAsync` and the
  request's `CancellationToken`, so validators with async rules (`MustAsync`,
  `CustomAsync`, ...) no longer throw `AsyncValidatorInvokedSynchronouslyException`.
- `ValidationPipelineBehavior` no longer throws `InvalidCastException` when
  validation fails on a request returning `ResultT<T>` or `PaginatedResult<T>`;
  it returns a `ValidationResultT<T>` or a failed `PaginatedResult<T>` with the
  validation errors. Unsupported response types now get an
  `InvalidOperationException` that names the type.

## [1.0.0] - 2026-09-03

First release of the `Baobab.SharedKernel.*` packages on NuGet.

### Changed
- **Rebrand**: renamed the project's namespaces from an earlier, inconsistent
  naming scheme to a single `Baobab.SharedKernel.*` identity across every
  project, namespace, and package.
- **Target framework**: moved from .NET 9 to .NET 10.
- **ID strategy**: replaced the `Ulid` value type with native `Guid`, generated via
  `Guid.CreateVersion7()` for the same sortable, time-ordered property Ulid provided.
- Introduced `Directory.Build.props`/`Directory.Packages.props` for centralized
  build settings and package versioning across all 5 projects.
- Consolidated `AuditableContext`/`AuditableIdentityDbContext` (moved to
  `Audits/Contexts/`, inlined the audit-entry-building logic previously split
  into a separate `AuditHelper` class) with hardened `SYSTEM_ADMIN_ID` handling
  and structured logging.
- Renamed `AddGlitchTipConfiguration` to `AddSentryConfiguration` (`GLITCHTIP_DSN`
  -> `SENTRY_DSN`); still Sentry-SDK/wire-compatible with self-hosted GlitchTip.
- Renamed `ISchemaStringValue` to `IProjectStringValue`.

### Added
- OutBox idempotence is now functional: `AddOutboxIdempotentConfig<TDbContext>`
  decorates every registered domain event handler via reflection (previously a
  no-op stub pending an unused Scrutor dependency), correlated through the new
  `IOutboxMessageContext` rather than the event's own embedded ID.
- Assembly-aware OutBox: `OutboxMessage.ExecutingAssembly` lets multiple
  services share one database without processing each other's events.
- AWS S3 file storage (`IAmazonSimpleStorageService`), push notifications
  (`IPushNotificationService`), API key/secret generation (`ApiKeyService`,
  `ApiSecretService`), and `SharedKernelTelemetry` (OpenTelemetry
  `ActivitySource`/`Meter`) for custom spans and metrics.
- Rate limiting configuration (`AddRateLimitConfig`).
- `ICurrentUserService` gained `TraceIdentifier`, `Channel`, `DeviceId`,
  `AppVersion`, `DeviceVersion`, and `BearerToken`, alongside the existing
  `IpAddress`/`UserAgent` (now properties rather than methods).

## [1.0.5] - 2024-01-15

### Added
- **Domain Layer**: rich value objects with validation (Money, EmailAddress,
  GhanaCardPersonalIdentificationNumber), a Result-pattern family (Result,
  Result\<T\>, ValidationResult, PaginatedResult\<T\>), reflection-based
  `EventFactory` for cross-assembly domain event reconstruction, a
  categorized error system, and `EntityExtra` for audit fields.
- **Application Layer**: full CQRS via MediatR, pipeline behaviors
  (Validation, Logging, UnitOfWork), a rich user context service with
  zone-based authorization, API key/secret management.
- **Infrastructure Layer**: Redis + memory caching, Amazon SES email,
  Hangfire background jobs with Polly retries, comprehensive claims-based
  `CurrentUserService`.
- **Persistence Layer**: assembly-aware OutBox pattern, audit system via
  `AuditableContext`, `HeroSpecification`-based query composition, automatic
  domain-event-to-outbox-message conversion.
- **Presentation Layer**: `BaseApiController`, global exception handling,
  Minimal API endpoint discovery, API versioning.

## [1.0.0] - 2023-12-01

### Added
- Initial 5-layer Clean Architecture structure.
- Domain-Driven Design primitives (`Entity`, `AggregateRoot`, `ValueObject`).
- Basic CQRS pattern and OutBox-based event publishing.
- PostgreSQL support via Entity Framework Core.

## Contributing

See [CONTRIBUTING.md](./CONTRIBUTING.md).
