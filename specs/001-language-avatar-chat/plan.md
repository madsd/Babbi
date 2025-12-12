# Implementation Plan: Babbi Conversational Language Learning

**Branch**: `001-language-avatar-chat` | **Date**: 2025-12-12 | **Spec**: specs/001-language-avatar-chat/spec.md
**Input**: Feature specification from specs/001-language-avatar-chat/spec.md

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

Build a mobile-friendly, FaceTime-style language learning web app where users talk to a friendly avatar (Babbi) using voice and receive responses in both text and voice, with bilingual switching (native ↔ target), coaching, scenarios, progress tracking, avatar selection, and at least one speaking game.

Implementation follows the constitution’s iterative approach: Phase 0 delivers an end-to-end demoable experience early, then we replace mocks with real implementations one by one (voice, AI, storage, auth).

## Technical Context

**Language/Version**: .NET (latest stable; pin via `global.json`) + .NET Aspire (latest stable; pin package versions)
**Primary Dependencies**: .NET Aspire AppHost, ASP.NET Core (API), Blazor Web App (frontend), Microsoft Agent Framework (.NET; prerelease allowed), Azure SDK (Storage Tables/Blobs)
**Storage**: Azure Storage Tables (entities) + Azure Blob Storage (optional artifacts); local dev uses Azurite (started externally; app consumes only connection string)
**Validation**: Manual smoke + demo scripts per phase; automated tests optional and not required for demo scope
**Target Platform**: Web app (mobile + desktop browsers); local dev on Windows; deploy target is Azure
**Project Type**: Web application (Aspire-orchestrated multi-project .NET solution)
**Performance Goals**: Smooth mobile UI; conversational turns feel responsive (target: first output quickly; typical turn < 5–8s depending on model/network)
**Constraints**: Microsoft/Azure services only; preview frameworks allowed with pinning + justification + rollback; Azurite external; no infinite scrolling chat UI; must support “no-mic demo mode”; MVP language pairs limited to English–French and English–Spanish
**Scale/Scope**: Demo/MVP; single-user or small-group demos; minimal production hardening

## Frontend/UX Framework Decision

We are open to non-.NET frontend frameworks; the choice here is based on speed-to-demo and the FaceTime-style UI requirement.

**Criteria**:
- Mobile-first layout and smooth UI interactions
- Easy integration with Azure AI Speech (voice) and low-friction local dev
- Minimal orchestration complexity with Aspire
- Ability to iterate quickly without over-building

**Chosen (for MVP)**: **Blazor Web App**
- Why: Best end-to-end simplicity with a .NET/Aspire backend; fast iteration for a small team; easy to keep auth/session concerns consistent; UI can still meet the FaceTime-like requirement.

**Alternative (viable)**: **React + TypeScript (SPA)**
- Why consider: Potentially faster UI iteration and more UI ecosystem options.
- Tradeoff: Adds a separate toolchain and runtime (Node) and requires a clear dev/prod hosting split (e.g., Azure Static Web Apps) plus extra orchestration work locally.

If we hit UI constraints with Blazor (animation/perf/UX polish), switch to React/TS without changing the API contract.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- Mobile-first UX addressed: FaceTime-style layout, touch-first controls, readable captions, accessibility basics
- Microsoft/Azure-only services: Microsoft Foundry (LLM), Azure AI Speech (STT/TTS), Azure Storage (Tables/Blobs), Entra ID (Phase 1+)
- Local run story: Azurite (external) + connection string; cloud services configured via environment variables; no-mic demo mode supports demos without microphone
- Framework/SDK pinning: `global.json` + pinned NuGet versions; any prerelease Agent Framework packages pinned + documented with rollback
- Iterative phases defined: Phase 0 demo login + demoable core flows; Phase 1+ swap in real AI/storage/auth incrementally
- Manual validation: Each phase includes a manual smoke script and clear success criteria

## Delivery Phases (Iterative)

### Phase 0: Mocked Experience (demoable end-to-end)

Goal: Users can complete the core journey end-to-end with minimal setup. Any mode that includes Babbi voice output requires Azure AI Speech configuration; when microphone is unavailable, the app remains demoable via "no-mic demo mode" (Speech still required).

- Demo login (mock/local)
- Select language pair (English–French or English–Spanish)
- Pick a scenario and experience a FaceTime-style session (no infinite scrolling chat)
- Captions for current user utterance + Babbi response
- Optional transcript drawer/modal for prior turns
- No-mic demo mode available (typed or preset utterances)
- Babbi responses can be stubbed/deterministic for reliability (AI can be mocked)
- Voice:
  - Voice output MUST require Azure AI Speech STT/TTS configuration (applies to voice mode and no-mic demo mode)
  - If Azure AI Speech is not configured, the app MUST block/disable starting conversation modes that require voice output and show setup guidance

Manual smoke:
- Complete User Story 1 happy path on mobile layout using demo login; verify captions + Babbi response; open transcript

### Phase 1: Real Implementations (replace mocks one-by-one)

Goal: Keep the same UX but swap in real services.

- AI: Microsoft Agent Framework backed by a Microsoft Foundry model deployment
- Persistence: Azure Storage Tables + optional Blobs (Azurite locally via connection string)
- Progress: Level 1–5 per language pair, updated by scenario/game completion
- Games: at least one speaking game round with immediate feedback

Manual smoke:
- Persisted profile + progress survive restart; session turn returns AI output; game round returns feedback

### Phase 2: Auth + Polish

Goal: Replace demo login with real auth and harden the demo.

- Auth: Microsoft Entra ID sign-in
- Improve guardrails and error states (network, speech failures)
- Refine scenario progression and coaching

Manual smoke:
- Entra sign-in works; no-mic demo mode still usable

## Constitution Check (Post-Design)

- All planned external services are Microsoft/Azure.
- Any prerelease packages are pinned and have a rollback path documented.

## Project Structure

### Documentation (this feature)

```text
specs/001-language-avatar-chat/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
src/
├── Babbi.AppHost/            # Aspire orchestrator
├── Babbi.ServiceDefaults/    # Aspire defaults (logging, health, etc.)
├── Babbi.ApiService/         # ASP.NET Core API (sessions, scenarios, profile, progress, games)
└── Babbi.Web/                # Blazor Web App (FaceTime-style UI)

# tests/ (OPTIONAL - include only if explicitly requested)
```

**Structure Decision**: Aspire multi-project .NET solution to orchestrate API + Web app locally and in Azure, while keeping a single repo and consistent configuration.

## Complexity Tracking

No constitution violations identified for this plan.
