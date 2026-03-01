```markdown
<!-- 
================================================================================
SYNC IMPACT REPORT - PruebaProyecto Constitution v1.0.0
================================================================================
Generated: 2026-03-01

SUMMARY OF CHANGES:
- Status: INITIAL CREATION
- Version: [NEW] 1.0.0 (initial adoption)
- Principles: 5 core principles added (I. Clean Architecture, II. Test-First, 
  III. API Documentation, IV. Semantic Versioning, V. Code Conventions)
- Sections Added: 
  * Technical Standards section (technology stack, dependencies, database strategy)
  * Development Workflow section (code organization, review process, quality gates)
  * Governance section (amendment process, compliance review, runtime guidance)

MODIFIED PRINCIPLES: None (initial creation)
REMOVED PRINCIPLES: None (initial creation)

DEPENDENT TEMPLATES REQUIRING UPDATES:
  ⚠️ PENDING: .specify/templates/plan-template.md 
     - Validate "Constitution Check" gates align with 5 principles defined
  ⚠️ PENDING: .specify/templates/spec-template.md 
     - Verify "Requirements" section complies with Technical Standards
  ⚠️ PENDING: .specify/templates/tasks-template.md
     - Ensure task categorization reflects principle-driven work
  ✅ VERIFIED: .specify/templates/constitution-template.md 
     - Template reference up to date

OUTSTANDING TODOs:
  - None; all placeholders resolved

COMPLIANCE STATUS:
  ✅ No remaining [BRACKET_TOKENS] in content
  ✅ Version string matches report (1.0.0)
  ✅ Dates in ISO format (YYYY-MM-DD)
  ✅ All principles are declarative and testable
  ✅ Governance section complete with amendment process

NEXT STEPS:
  1. Review plan-template.md, spec-template.md, tasks-template.md for alignment
  2. Update README.md or DEVELOPMENT_GUIDE.md with reference to constitution
  3. Commit constitution.md with message: 
     "docs: adopt PruebaProyecto Constitution v1.0.0 
     (Clean Architecture + TDD governance for .NET project)"

================================================================================
-->

# PruebaProyecto Constitution

## Core Principles

### I. Clean Architecture Discipline

Every feature implementation MUST respect the four-layer architecture: Domain → Application → Infrastructure → API.
Each layer has non-negotiable responsibilities: Domain contains entities and repository interfaces; Application contains use cases and business logic; Infrastructure implements data access and external services; API exposes REST controllers and DTOs. Cross-layer dependencies MUST flow unidirectional from outer layers to inner layers only. No layer skipping (e.g., API directly accessing Infrastructure) is permitted.

### II. Test-First Development (NON-NEGOTIABLE)

All new features MUST follow Test-First Driven Development (TDD): tests are written first, user acceptance is obtained, tests initially fail, then implementation follows. Minimum coverage requirements: Unit Tests for Domain logic and Application use cases; Integration Tests for API endpoints and cross-layer interactions. Red-Green-Refactor cycle is strictly enforced in code reviews.

### III. API Documentation & Contracts

Every API endpoint MUST be properly documented using Swagger/OpenAPI annotations. Changes to API contracts (request/response shapes, status codes) MUST be reflected in documentation before code changes are merged. Backward compatibility MUST be maintained or breaking changes explicitly documented with version numbering. DTOs MUST use consistent naming (PascalCase properties) and MUST not expose domain entities directly.

### IV. Semantic Versioning

All releases MUST follow MAJOR.MINOR.PATCH semantic versioning. MAJOR version increments for breaking API changes or architectural refactors; MINOR version increments for new features and non-breaking enhancements; PATCH version increments for bug fixes and documentation updates. Version strings MUST be stored in the VERSION file and in NuGet package metadata.

### V. Code Conventions & Observability

All code MUST adhere to established naming conventions (PascalCase for classes/methods/properties, camelCase for local variables, UPPER_SNAKE_CASE for constants, Interface prefix `I`). Logging MUST be implemented at service boundaries (Application layer) and infrastructure interactions (Infrastructure layer). Health checks MUST be exposed via the HealthController and periodically verified in production environments.

## Technical Standards

**Technology Stack**: .NET 10, ASP.NET Core, Entity Framework Core, Swagger/OpenAPI

**Language Version**: C# 14.0 features are permitted and encouraged where appropriate; target framework is .NET 10.0 (net10.0)

**Dependency Management**: NuGet packages are managed through .csproj files; security vulnerability scanning MUST be performed on all dependencies before updates; deprecated package versions are NOT permitted

**Database Strategy**: Entity Framework Core is the mandatory data access layer; migrations MUST be committed to source control; database schema changes MUST have corresponding EF Core migrations; no raw SQL outside of intentional complex queries documented with rationale

**API Versioning**: Current API version is v1 by default; future versions follow MAJOR.MINOR scheme; versioning MUST be applied via URL prefix (e.g., `/api/v1/endpoint`) and NOT via query parameters

## Development Workflow

**Code Organization**: New features are developed on feature branches named `[###]-feature-description`; each feature branch MUST include Domain models, Repository interfaces, Use Cases, and API Controllers for completeness.

**Code Review Requirements**: All code changes require review and approval before merging to main; reviewers MUST verify Clean Architecture compliance, TDD methodology adherence, API documentation updates, and naming convention compliance. Reviews MUST check that corresponding test files are updated.

**Quality Gates**: Builds MUST pass successfully (compilation without warnings); all unit and integration tests MUST pass; code MUST conform to established naming conventions; no merged code is permitted to reduce existing test coverage. Pull requests without passing tests are not approved.

**Feature Completeness**: A feature is considered complete only when: Domain layer has entities and repository interfaces, Application layer has corresponding use cases, Infrastructure layer has persistence implementations, API layer has controllers and DTOs, both Unit and Integration tests are written and passing, Swagger documentation is updated.

## Governance

This constitution supersedes all other development practices and guidelines in the PruebaProyecto project. All contributors MUST comply with these principles.

**Amendment Process**: Proposed amendments to this constitution MUST be documented with clear rationale and impact analysis; amendments are approved via discussion and consensus among the development team before implementation; when approved, amendments MUST be reflected in a new version increment and committed to source control.

**Compliance Review**: During code reviews, reviewers are responsible for verifying constitution compliance; framework violations MUST be documented as blocking issues; consistently violating contributors require coaching and training on constitutional principles.

**Runtime Guidance**: For detailed implementation guidance, developers SHOULD reference [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md) for code conventions and [README.md](README.md) for project structure and setup instructions.

**Version**: 1.0.0 | **Ratified**: 2026-03-01 | **Last Amended**: 2026-03-01
