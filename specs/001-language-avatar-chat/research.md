# Research: Babbi Conversational Language Learning

Date: 2025-12-12
Feature: [specs/001-language-avatar-chat/spec.md](spec.md)

## Decisions

### Decision: Use .NET + Aspire for backend orchestration
- Rationale: Matches requested stack; simplifies local run and Azure deployment; consistent configuration.
- Alternatives considered:
  - Plain ASP.NET Core without Aspire: simpler, but loses orchestration/standardization.

### Decision: Frontend framework = Blazor Web App
- Rationale: Strong fit for a FaceTime-style, mobile-first UI; integrates cleanly with Aspire and ASP.NET Core; minimizes cross-stack complexity while keeping the frontend stack .NET-first.
- Alternatives considered:
  - React/TypeScript SPA: great UX, but adds separate build toolchain and integration work.

Switching criteria (if needed): If Blazor becomes a blocker for mobile performance or UI polish (animation/layout complexity), switch to React/TypeScript while keeping the same API contract.

### Decision: AI interactions via Microsoft Agent Framework (.NET)
- Rationale: Requested explicitly; supports tool/function calling patterns; can evolve toward more orchestration without rework.
- Notes:
  - Agent Framework packages may be prerelease; allowed by constitution if pinned and documented.

### Decision: Model host = Microsoft Foundry (formerly Azure AI Foundry)
- Rationale: Microsoft/Azure-only services requirement; enterprise-ready deployments.
- Model choice (initial): A mid-tier chat model suitable for multilingual dialogue (e.g., `gpt-5-mini` or `gpt-4.1-mini`) deployed in Foundry.
- Alternatives considered:
  - Azure OpenAI direct: still Microsoft; viable fallback if Foundry project setup is not available.

### Decision: Voice = Azure AI Speech (STT + TTS)
- Rationale: Microsoft service; supports multilingual STT/TTS; meets “voice + text” requirement.
- Alternatives considered:
  - Browser Web Speech API: simpler, but not guaranteed consistent across devices and not an Azure service.

### Decision: Persistence = Azure Storage Tables + Blobs
- Rationale: Requested explicitly; Tables for structured entities; Blobs for optional artifacts (audio, images).
- Local dev: Azurite started externally; app uses only connection string.
- Alternatives considered:
  - Cosmos DB: richer querying, but not required for MVP and not requested.

### Decision: Auth phases = Phase 0 demo login → Phase 1+ Microsoft Entra ID
- Rationale: Follows constitution “mock-first”; keeps Phase 0 demo friction low while enabling real sign-in later.

### Decision: MVP language pairs = English–French and English–Spanish
- Rationale: Constrains scope while proving bilingual switching.

### Decision: Transcript UX = optional drawer/modal (no scrolling main UI)
- Rationale: Preserves FaceTime-style layout while still enabling review/accessibility.

### Decision: Progress model = Level 1–5 per language pair
- Rationale: Simple, demo-friendly, supports iterative refinement.

## Open Questions (for later phases)

- Exact initial scenario set (names and learning goals) for MVP.
- Exact progress advancement rules (e.g., how many completions to level up).
- Whether to store raw audio blobs in Phase 1 or keep transcript-only for MVP.
