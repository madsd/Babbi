<!--
SYNC IMPACT REPORT

- Version change: 1.0.0 → 1.1.0
- Modified principles: None
- Added sections: None
- Added principles: 6) Iterative, User-Testable Phases
- Removed sections: None
- Templates requiring updates:
	- ✅ updated: .specify/templates/spec-template.md
	- ✅ updated: .specify/templates/plan-template.md
	- ✅ updated: .specify/templates/tasks-template.md (no change required)
	- ✅ updated: .specify/templates/checklist-template.md (no change required)
	- ✅ updated: .specify/templates/agent-file-template.md (no change required)
- Follow-up TODOs:
	- TODO(RATIFICATION_DATE): Unknown original adoption date; set when known.
-->

# Babbi Constitution

This constitution defines non-negotiable engineering rules for Babbi: a mobile-friendly demo
web app that can run locally while using Microsoft/Azure online services.

## Core Principles

### 1) Mobile-First Demo UX
The product MUST prioritize mobile usability and demo clarity.

- All user-facing pages MUST be responsive and usable on small screens.
- Default flows MUST work with touch input and slow/variable network.
- Prefer simple, obvious interactions over feature completeness.

Rationale: The primary success metric is a smooth demo on mobile devices.

### 2) Microsoft + Azure Only
The app MUST only use Microsoft and Azure services.

- Cloud services MUST be from Azure (e.g., Azure App Service, Azure Static Web Apps, Azure
	Storage, Azure Cosmos DB, Azure AI, Microsoft Entra ID).
- Third-party SaaS dependencies (auth, analytics, payments, email, etc.) MUST NOT be required.
- Open-source libraries/frameworks are allowed, but hosted services MUST remain Microsoft/Azure.

Rationale: Keeps the demo aligned with Microsoft/Azure ecosystem constraints.

### 3) Local-First Execution (Cloud-Optional)
The app MUST be runnable locally for demos and development.

- Local run MUST work with either:
	- a local emulator where available (e.g., Azurite for Storage), OR
	- Azure dev resources configured via environment variables.
- The app MUST fail gracefully when optional cloud dependencies are unavailable.

Rationale: Ensures the demo works even without perfect connectivity.

### 4) Latest Stable by Default; Preview Allowed with Guardrails
We target the latest stable releases of frameworks and SDKs. Preview versions are allowed.

- Prefer latest stable versions for production-like demo reliability.
- Preview/pre-release versions MAY be used when they unlock a needed capability or significantly
	improve developer velocity.
- When using preview versions:
	- The reason MUST be documented in the feature spec or plan.
	- Versions MUST be pinned/locked (no floating pre-release ranges).
	- A rollback path MUST be described (how to revert to a stable version).

Rationale: Enables showcasing new tech while avoiding unreproducible builds.

### 5) Demo-Appropriate Quality Gates (No Mandatory Automated Testing)
Automated testing is NOT required for this project unless explicitly requested for a feature.

- PRs/features MUST include manual validation steps that a reviewer can follow.
- A feature MUST include a short "Demo Script" or "Manual Smoke" checklist when it changes
	user-visible behavior.
- If tests are added for a feature, they SHOULD follow test-first discipline for that feature.

Rationale: Optimizes for rapid demo iteration while keeping changes verifiable.

### 6) Iterative, User-Testable Phases (Mock → Implement Incrementally)
Features MUST be delivered in clear, user-testable phases.

- Phase 0 (Mocked Experience): Build the UI and user flows with mocked data or stubbed APIs so
	users can click through a coherent experience early.
- Phase 1+ (Real Implementations): Replace mocks with real technical implementations one by one
	(e.g., auth, storage, data, AI), keeping the experience demoable at each step.
- Each phase MUST define what a user can do and how we manually validate it.

Rationale: Keeps momentum, enables early feedback, and reduces integration risk.

## Technology & Services Constraints

- The frontend MUST be mobile-friendly and accessible (semantic HTML, reasonable contrast,
	keyboard navigation where applicable).
- Configuration MUST use environment variables and local `.env`-style patterns.
- Secrets MUST NOT be committed; local dev SHOULD use Azure Developer CLI (`azd`) or
	`az`-managed credentials when applicable.
- Logging MUST be structured enough to debug (at minimum: level, message, timestamp, correlation
	id/request id when available).

## Workflow & Quality Gates

- Every feature MUST have a spec and a plan generated from the `.specify` workflow.
- Every plan MUST include a "Constitution Check" section and explicitly address:
	- Mobile-first considerations
	- Microsoft/Azure-only compliance
	- Local run story (emulator vs Azure dev resources)
	- Framework version choice (stable vs preview) and pinning
	- Manual validation steps (and optional tests)
	- Iterative phases (mocked experience → incremental implementation plan)
- Keep changes small and demo-focused; avoid building large abstractions.

## Governance

This constitution supersedes local conventions, templates, and habits.

- Compliance review: Every feature plan and PR MUST state how it satisfies Core Principles.
- Amendment process:
	- Propose changes via a dedicated docs PR.
	- Include rationale, impact, and any required template updates.
	- Update version according to the versioning policy below.
- Versioning policy (SemVer):
	- MAJOR: Backward-incompatible governance change or principle removal/redefinition.
	- MINOR: New principle/section or material expansion of requirements.
	- PATCH: Clarifications, wording fixes, non-semantic refinements.

**Version**: 1.1.0 | **Ratified**: TODO(RATIFICATION_DATE): Unknown original adoption date. | **Last Amended**: 2025-12-12
