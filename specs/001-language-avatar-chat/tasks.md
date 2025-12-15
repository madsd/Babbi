# Tasks: Babbi Conversational Language Learning

**Input**: Design documents in `specs/001-language-avatar-chat/` (plan.md, spec.md, data-model.md, contracts/openapi.yaml, research.md, quickstart.md)

**Notes**
- Tests are NOT included because the feature spec + constitution make automated tests optional.
- Each user story phase is independently demoable via manual validation.

---

## Phase 1: Setup (Shared Infrastructure)

- [X] T001 Create global.json to pin .NET SDK version at repo root (global.json)
- [X] T002 Create Aspire solution + projects per plan in src/ (src/Babbi.AppHost/, src/Babbi.ServiceDefaults/, src/Babbi.ApiService/, src/Babbi.Web/)
- [X] T003 [P] Add baseline repo documentation for local run prerequisites in specs/001-language-avatar-chat/quickstart.md
- [X] T004 Configure Aspire app composition in src/Babbi.AppHost/Program.cs (reference ApiService + Web, wire env vars)
- [X] T005 Configure defaults (health, logging) in src/Babbi.ServiceDefaults/Extensions.cs
- [X] T006 [P] Add baseline configuration files in src/Babbi.ApiService/appsettings.json and src/Babbi.Web/appsettings.json

---

## Phase 2: Foundational (Blocking Prerequisites)

- [X] T007 Add core DTOs used across endpoints in src/Babbi.ApiService/Contracts/*.cs
- [X] T008 Add configuration option bindings in src/Babbi.ApiService/Configuration/StorageOptions.cs, src/Babbi.ApiService/Configuration/AzureSpeechOptions.cs, src/Babbi.ApiService/Configuration/FoundryOptions.cs
- [X] T009 Add centralized error handling + ProblemDetails in src/Babbi.ApiService/Middleware/ProblemDetailsMiddleware.cs and wire it in src/Babbi.ApiService/Program.cs
- [X] T010 Add health endpoint and Aspire health checks in src/Babbi.ApiService/Program.cs (maps /api/health)
- [X] T011 Add Table Storage client + repository base in src/Babbi.ApiService/Storage/TableStorageClientFactory.cs and src/Babbi.ApiService/Storage/TableNames.cs
- [X] T012 Add Azurite connection string consumption via ConnectionStrings__Storage in src/Babbi.ApiService/Program.cs (fail with clear message if missing)
- [X] T013 Add static app content loader (avatars/scenarios) in src/Babbi.ApiService/AppData/AppDataLoader.cs and src/Babbi.ApiService/AppData/avatars.json
- [X] T014 Add an API client wrapper in the web app in src/Babbi.Web/Services/BabbiApiClient.cs

**Checkpoint**: API and Web run under Aspire; configuration + storage wiring exists; no user-story endpoints yet.

---

## Phase 3: User Story 1 — FaceTime-Style Conversation With Babbi (Priority: P1) 🎯 MVP

**Goal**: Demo login, language selection, scenario selection, and a FaceTime-like session with captions + Babbi response in voice+text (voice mode requires Azure Speech), plus transcript drawer/modal.

**Independent Validation**: On mobile layout, complete: demo login → select EN–FR or EN–ES → start scenario → submit one turn → see captions + Babbi response; open transcript drawer.

- [X] T015 [P] [US1] Implement demo login endpoint `/api/demo-login` in `src/Babbi.ApiService/Endpoints/DemoLoginEndpoints.cs`
- [X] T016 [P] [US1] Implement in-memory demo identity/session store in `src/Babbi.ApiService/Auth/DemoSessionStore.cs`
- [X] T017 [US1] Wire demo auth (header/token) middleware in `src/Babbi.ApiService/Auth/DemoAuthMiddleware.cs` and register in `src/Babbi.ApiService/Program.cs`
- [X] T018 [P] [US1] Implement profile endpoints `/api/profile` (GET/PUT) in `src/Babbi.ApiService/Endpoints/ProfileEndpoints.cs`
- [X] T019 [P] [US1] Add scenarios endpoint `/api/scenarios` backed by static JSON in `src/Babbi.ApiService/Endpoints/ScenarioEndpoints.cs`
- [X] T020 [P] [US1] Implement session create endpoint `/api/sessions` in `src/Babbi.ApiService/Endpoints/SessionEndpoints.cs`
- [X] T021 [P] [US1] Implement turn endpoint `/api/sessions/{sessionId}/turns` with stubbed Babbi responses in `src/Babbi.ApiService/Endpoints/TurnEndpoints.cs`
- [X] T022 [P] [US1] Add conversation transcript persistence-in-memory (Phase 0) in `src/Babbi.ApiService/Services/InMemoryConversationStore.cs`

- [X] T023 [P] [US1] Create demo login page in `src/Babbi.Web/Components/Pages/DemoLogin.razor`
- [X] T024 [P] [US1] Create language selection UI (EN–FR / EN–ES) in `src/Babbi.Web/Components/Pages/LanguageSetup.razor`
- [X] T025 [P] [US1] Create scenario picker UI in `src/Babbi.Web/Components/Pages/ScenarioPicker.razor`
- [X] T026 [US1] Create FaceTime-style conversation screen (no scrolling main UI) in `src/Babbi.Web/Components/Pages/Conversation.razor`
- [X] T027 [P] [US1] Implement transcript drawer/modal component in `src/Babbi.Web/Components/TranscriptDrawer.razor`
- [X] T028 [US1] Implement no-mic demo mode input (typed/preset) in `src/Babbi.Web/Components/ConversationInputNoMic.razor`

- [X] T029 [P] [US1] Add Azure Speech integration (Phase 0 voice mode) wrapper service in `src/Babbi.Web/Services/AzureSpeechService.cs`
- [X] T030 [US1] Add JS interop for mic capture + Speech SDK (or REST) in `src/Babbi.Web/wwwroot/speech/speech.js` and `src/Babbi.Web/Services/SpeechInterop.cs`
- [X] T031 [US1] Enforce "Speech required for voice mode" gating UX in `src/Babbi.Web/Components/Pages/Conversation.razor` (disable voice if Speech not configured)

- [X] T032 [US1] Update Phase 0 manual smoke steps to match implementation details in `specs/001-language-avatar-chat/quickstart.md`

**Checkpoint**: US1 is demoable end-to-end with stubbed AI; voice mode works when Azure Speech is configured; no-mic mode always works.

---

## Phase 4: User Story 2 — Persist Progress and Adapt Difficulty (Priority: P2)

**Goal**: Persist profile + progress in Table Storage (Azurite local), show progress indicator, and adapt scenarios by level 1–5.

**Independent Validation**: Start session, complete a turn, close app, restart, log in again, and see saved profile + level; scenario list changes based on level.

- [X] T033 [P] [US2] Implement `UserProfile` table repository in `src/Babbi.ApiService/Storage/UserProfileRepository.cs`
- [X] T034 [P] [US2] Implement `ConversationSession` table repository in `src/Babbi.ApiService/Storage/ConversationSessionRepository.cs`
- [X] T035 [P] [US2] Implement `ConversationTurn` table repository in `src/Babbi.ApiService/Storage/ConversationTurnRepository.cs`
- [X] T036 [P] [US2] Implement `Progress` table repository in `src/Babbi.ApiService/Storage/ProgressRepository.cs`
- [X] T037 [US2] Switch profile/session/turn endpoints to use repositories (instead of in-memory) in `src/Babbi.ApiService/Endpoints/ProfileEndpoints.cs` and `src/Babbi.ApiService/Endpoints/TurnEndpoints.cs`
- [X] T038 [US2] Add `/api/progress` endpoint in `src/Babbi.ApiService/Endpoints/ProgressEndpoints.cs`
- [X] T039 [US2] Implement level advancement rule (simple, user-visible) in `src/Babbi.ApiService/Services/ProgressService.cs`
- [X] T040 [US2] Apply level gating for scenarios in `src/Babbi.ApiService/Endpoints/ScenarioEndpoints.cs`

- [X] T041 [US2] Display progress level in UI in `src/Babbi.Web/Components/ProgressBadge.razor` and wire into `src/Babbi.Web/Components/Pages/Conversation.razor`
- [X] T042 [US2] Add “returning user resume” behavior (load profile + progress) in `src/Babbi.Web/Services/BabbiApiClient.cs`

- [X] T043 [US2] Update manual smoke steps for persistence + restart in `specs/001-language-avatar-chat/quickstart.md`

---

## Phase 5: User Story 3 — Choose an Avatar With Distinct Personality (Priority: P3)

**Goal**: User can choose an avatar (Babbi + others), see it reflected in UI, and have responses adopt persona.

**Independent Validation**: Switch avatar, start session, and observe visual change + different response tone.

- [X] T044 [P] [US3] Add additional avatars to static data in `src/Babbi.ApiService/AppData/avatars.json`
- [X] T045 [US3] Add avatar selection UI in `src/Babbi.Web/Components/Pages/AvatarPicker.razor`
- [X] T046 [US3] Persist selected avatar via profile update in `src/Babbi.Web/Services/BabbiApiClient.cs` (calls `/api/profile`)
- [X] T047 [US3] Ensure avatar appears on conversation screen in `src/Babbi.Web/Components/AvatarView.razor` and `src/Babbi.Web/Components/Pages/Conversation.razor`
- [X] T048 [US3] Add persona prompt shaping for stubbed responses (Phase 0) in `src/Babbi.ApiService/Services/BabbiResponseComposer.cs`

---

## Phase 6: User Story 4 — Play Quick Language Games (Priority: P4)

**Goal**: Implement at least one speaking game (animal picture or native-word prompt) with immediate feedback.

**Independent Validation**: Start game, see prompt, speak/enter answer, and receive correct/incorrect feedback + the correct target-language answer.

- [X] T049 [P] [US4] Add games catalog endpoint `/api/games` in `src/Babbi.ApiService/Endpoints/GameEndpoints.cs`
- [X] T050 [US4] Add game round endpoint `/api/games/{gameId}/rounds` in `src/Babbi.ApiService/Endpoints/GameRoundEndpoints.cs`
- [X] T051 [US4] Implement game evaluation logic (transcript matching + simple hints) in `src/Babbi.ApiService/Services/GameEvaluationService.cs`
- [X] T052 [US4] Persist game rounds in Table Storage in `src/Babbi.ApiService/Storage/GameRoundRepository.cs`

- [X] T053 [US4] Add game picker page in `src/Babbi.Web/Components/Pages/Games.razor`
- [X] T054 [US4] Add animal-picture game UI + prompt rendering in `src/Babbi.Web/Components/Pages/GameAnimalPicture.razor`
- [X] T055 [US4] Add animal prompt images (or placeholders) in `src/Babbi.Web/wwwroot/images/animals/`
- [X] T056 [US4] Wire game round calls in `src/Babbi.Web/Services/BabbiApiClient.cs` and render feedback in `src/Babbi.Web/Components/GameFeedback.razor`

- [X] T057 [US4] Update manual smoke steps for games in `specs/001-language-avatar-chat/quickstart.md`

---

## Phase 7: Polish & Cross-Cutting Concerns

- [ ] T058 [P] Add consistent user-facing error states (network, speech failures) in `src/Babbi.Web/Components/ErrorBanner.razor`
- [ ] T059 Add API-side logging with correlation id propagation in `src/Babbi.ApiService/Observability/CorrelationIdMiddleware.cs` and wire in `src/Babbi.ApiService/Program.cs`
- [ ] T060 [P] Add API request/response size guards for safety in `src/Babbi.ApiService/Middleware/RequestLimitsMiddleware.cs`
- [ ] T061 Update `specs/001-language-avatar-chat/contracts/openapi.yaml` to match implemented DTOs and status codes
- [ ] T062 Validate the full quickstart end-to-end and update `specs/001-language-avatar-chat/quickstart.md` with any missing env vars or steps

---

## Phase 8: AI Integration (Agent Framework + Foundry) (Phase 1 requirement)

- [ ] T063 [P] Add NuGet pinning strategy for prerelease packages (Directory.Packages.props or central package management) and document rollback path
- [ ] T064 Add Foundry client wrapper in `src/Babbi.ApiService/AI/FoundryChatClient.cs` (uses FoundryOptions)
- [ ] T065 Add Agent Framework orchestration wrapper in `src/Babbi.ApiService/AI/BabbiAgent.cs` (persona + tool hooks)
- [ ] T066 Add bilingual behavior + clarifying-question loop logic in `src/Babbi.ApiService/AI/ConversationPolicy.cs` (FR-008–FR-010)
- [ ] T067 Add coaching generation (pronunciation + phrasing suggestions) in `src/Babbi.ApiService/AI/CoachingPolicy.cs` (FR-011–FR-012)
- [ ] T068 Wire Turn endpoint to call AI when configured; keep deterministic stub fallback for Phase 0 in `src/Babbi.ApiService/Endpoints/TurnEndpoints.cs`
- [ ] T069 Render coaching payload in UI in `src/Babbi.Web/Components/CoachingPanel.razor` and wire into `src/Babbi.Web/Components/Pages/Conversation.razor`

---

## Phase 9: Entra ID Auth (Phase 1+ requirement)

- [ ] T070 Configure Entra sign-in in web app (OIDC) in `src/Babbi.Web/Program.cs`
- [ ] T071 Configure API auth (JWT/cookies) in `src/Babbi.ApiService/Program.cs`
- [ ] T072 Replace demo auth with Entra auth (keep demo login only for Phase 0) in `src/Babbi.ApiService/Auth/*`
- [ ] T073 Update quickstart with Entra local-dev steps and required env vars in `specs/001-language-avatar-chat/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup (Phase 1) → blocks everything else
- Foundational (Phase 2) → blocks all user stories
- User Stories (Phase 3+) can proceed sequentially in priority order: **US1 → US2 → US3 → US4**
- Polish (Phase 7) runs after the MVP story set you want to demo

### User Story Dependencies

Dependency graph (recommended):

US1 -> US2 -> US3 -> US4

- US1 is the MVP anchor and should be built first.
- US2 depends on US1 for UI flows and endpoints to persist.
- US3 depends on US1’s conversation UI and profile storage (best after US2).
- US4 depends on US1’s voice/text input patterns and benefits from US2 storage.

---

## Parallel Execution Examples

### User Story 1

- In parallel:
  - `T015` + `T018` + `T019` (separate endpoint files in `src/Babbi.ApiService/Endpoints/`)
  - `T023` + `T024` + `T025` (separate pages in `src/Babbi.Web/Components/Pages/`)
  - `T027` + `T028` (separate UI components)

### User Story 2

- In parallel:
  - `T033` + `T034` + `T035` + `T036` (separate repository files in `src/Babbi.ApiService/Storage/`)

### User Story 4

- In parallel:
  - `T049` + `T050` (separate endpoint files)
  - `T055` (static assets in `src/Babbi.Web/wwwroot/images/animals/`) while API logic is built

### User Story 3

- In parallel:
  - `T044` (static avatar config in `src/Babbi.ApiService/AppData/avatars.json`) and `T045` (UI in `src/Babbi.Web/Components/Pages/AvatarPicker.razor`)
