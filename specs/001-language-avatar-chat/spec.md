# Feature Specification: Babbi Conversational Language Learning

**Feature Branch**: `001-language-avatar-chat`  
**Created**: 2025-12-12  
**Status**: Draft  
**Input**: User description: "I want to build an app for learning new languages. The learning style is conversational where you will be chatting with an avatar. The avatars name is Babbi and is a friendly and likable fictional character. Users will choose a native language and a target langauge to learn. The avatar will be fluent in both langauges and can switch fluently when needed. Users can choose from a variaty of conversational situation and will start with very simple dialogs, that will evolve as the user gets better. The dialog is driving by AI and the user speaks to the avatar. Responses will be returned both in voice and text. User can ask clarifying questions in native langauge. The avatar will help guide the user with pronounciation help and suggestions for better phrasing when it can help progress the learning. The user interface should not have scrolling like a typical chat, but be more like \"face-timing\" with the avatar. Users can log in and configure language and select from a few different avatars with specific visual and personality charateristics. User progress should be persisted. The app will also contain a few language learning games like seeing an animal picture or word in the native langauge and then having to say the name in the target learning langauge."

## Clarifications

### Session 2025-12-12

- Q: What sign-in approach should we use across iterative phases? → A: Phase 0 demo login (mock/local) → Phase 1+ Microsoft Entra ID sign-in.
- Q: Which language pairs should be supported for MVP? → A: English–French and English–Spanish.
- Q: How should voice capabilities work in Phase 0? → A: Phase 0 uses real voice input/output for the core loop, with a “no-mic demo mode” fallback.
- Q: For Phase 0, is Azure AI Speech required for the voice-mode core loop? → A: Yes. Voice mode requires Azure AI Speech STT/TTS to be configured; if not configured, the app MUST disable/block voice mode and guide the user to configure Speech, while still offering “no-mic demo mode”.
- Q: How should users review conversation history without a scrolling chat UI? → A: Show current turn captions, plus an optional Transcript drawer/modal (main UI remains non-scrolling).
- Q: How should progress be represented for MVP? → A: Level 1–5 per language pair, increased when the user completes scenarios/games.

## User Scenarios & Validation *(mandatory)*

### User Story 1 - Start a FaceTime-Style Conversation With Babbi (Priority: P1)

As a learner, I want to sign in, choose my native language and target language, pick a simple conversation situation, and talk to Babbi using my voice so I can practice speaking in a guided way.

**Why this priority**: This is the core learning experience (conversational speaking + immediate feedback) and is the primary demo flow.

**Independent Validation**: On a mobile device (or narrow browser width), a user can sign in, select languages, pick a scenario, speak at least one turn, and receive Babbi’s response in both text and voice, with at least one piece of coaching (pronunciation help or better phrasing).

**Acceptance Scenarios**:

1. **Given** a signed-in user with native+target languages selected, **When** they start a scenario and speak a simple phrase, **Then** Babbi replies with both a readable text response and a spoken response.
2. **Given** a user in an active conversation, **When** they ask a clarifying question in their native language, **Then** Babbi answers in the native language and returns the learner back to the target-language conversation.
3. **Given** a user speaks with a likely mispronunciation or unnatural phrasing, **When** Babbi detects an opportunity to help, **Then** Babbi provides a friendly suggestion (what to say instead and why) without stopping the conversation.
4. **Given** a user is on the conversation screen, **When** they continue exchanging turns, **Then** the UI remains “FaceTime-like” (no endless scrolling transcript; focus remains on the avatar and current turn).

---

### User Story 2 - Persist Progress and Adapt Difficulty Over Time (Priority: P2)

As a learner, I want my progress to be saved and for conversations to gradually become more complex as I improve so I can keep learning without restarting from zero.

**Why this priority**: Persistence and progression turn a demo into a learning product; they also let a returning user quickly demonstrate advancement.

**Independent Validation**: Complete a short session, close/reopen the app, sign back in, and verify the user sees their saved language pair, a visible progress indicator, and an appropriate next-level conversation prompt.

**Acceptance Scenarios**:

1. **Given** a user completes a conversation session, **When** they return later, **Then** the app remembers their native language, target language, chosen avatar, and a visible progress summary.
2. **Given** a user’s progress increases, **When** they start a new session in the same scenario family, **Then** the dialogue complexity increases in a noticeable but not overwhelming way.

---

### User Story 3 - Choose an Avatar (Including Babbi) With Distinct Personality (Priority: P3)

As a learner, I want to choose from a small set of avatars with different visual styles and personality traits so I can pick a tutor I like.

**Why this priority**: Personalization increases engagement and supports different learning preferences; Babbi remains the flagship default.

**Independent Validation**: A signed-in user can switch avatars, see the avatar visually change on the conversation screen, and experience a clearly different tone (e.g., more playful vs more formal) while still being helpful.

**Acceptance Scenarios**:

1. **Given** a user is signed in, **When** they change their avatar selection, **Then** the conversation screen reflects the new avatar and future responses match the avatar’s personality profile.
2. **Given** the user selects Babbi, **When** they start a session, **Then** Babbi consistently behaves as friendly, likable, and supportive.

---

### User Story 4 - Play Quick Language Games (Priority: P4)

As a learner, I want short games (e.g., identify an animal from a picture and say it in my target language) so I can practice vocabulary and speaking with immediate feedback.

**Why this priority**: Games add variety and provide fast “wins” during a demo.

**Independent Validation**: Start a game, view a prompt, speak an answer, and receive pass/fail feedback plus the correct word/phrase in the target language.

**Acceptance Scenarios**:

1. **Given** a user starts an “animal picture” round, **When** they speak the animal name in the target language, **Then** the system evaluates it and provides immediate feedback and the correct answer.
2. **Given** a user answers incorrectly, **When** feedback is shown, **Then** it includes a short pronunciation hint and a suggested phrase to repeat.

### Edge Cases

- User denies microphone permission or the device has no microphone available.
- Speech recognition produces low-confidence text or an empty transcript.
- Network connectivity is slow or lost mid-session.
- Target language is selected that is not available for voice input/output.
- User speaks in the wrong language for the current step.
- AI output includes content that is off-topic, unsafe, or not appropriate for a learning context.
- Progress persistence fails temporarily (user should not lose the ability to continue practicing).

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST allow users to sign in.
- **FR-001a**: System MUST support iterative auth delivery: Phase 0 provides a demo login (mock/local), and Phase 1+ provides real sign-in using Microsoft Entra ID.
- **FR-002**: System MUST allow users to set a native language and a target learning language.
- **FR-002a**: For MVP, system MUST support selecting only these language pairs: English–French and English–Spanish.
- **FR-003**: System MUST allow users to choose from a set of conversation situations (scenarios) suitable for beginners and beyond.
- **FR-004**: System MUST provide a FaceTime-style conversation UI that prioritizes the avatar and current turn and avoids an infinite scrolling chat history.
- **FR-004a**: System MUST show readable captions for the current user utterance and the current Babbi response.
- **FR-004b**: System MUST provide an optional transcript drawer/modal for reviewing prior turns without converting the main conversation UI into a scrolling chat.
- **FR-005**: Users MUST be able to speak to the avatar during conversations.
- **FR-005a**: Phase 0 MUST support real voice input for the core conversation loop, and MUST also provide a “no-mic demo mode” that lets a user proceed without microphone access.
- **FR-006**: System MUST present the user’s spoken input as text (so the user can see what the system understood).
- **FR-007**: System MUST return avatar responses in both text and voice.
- **FR-007a**: In "no-mic demo mode", user input MUST be possible without speech (e.g., pre-defined utterances or typed input), and Babbi responses MUST still be returned in both text and voice (requires Azure AI Speech TTS to be configured).
- **FR-008**: System MUST support the avatar switching between the native language and target language as needed.
- **FR-009**: Users MUST be able to ask clarifying questions in their native language during a conversation.
- **FR-010**: System MUST provide clarifying answers in the native language and then guide the user back to the target-language practice.
- **FR-011**: System MUST provide pronunciation help when it can help the learner progress (e.g., hints, repeat prompts, targeted feedback).
- **FR-012**: System MUST suggest better phrasing when it can help the learner progress (including an example of the improved phrasing).
- **FR-013**: System MUST begin with very simple dialogues and evolve the dialogue complexity as the user improves.
- **FR-014**: System MUST persist user configuration (native language, target language, avatar choice).
- **FR-015**: System MUST persist user progress over time.
- **FR-015a**: For MVP, system MUST represent progress as a Level 1–5 per language pair.
- **FR-015b**: System MUST increase the level when the user completes scenario sessions and/or game rounds, using clear, user-visible rules.
  - MVP rule: Level increases by +1 (max 5) after either (a) 3 completed scenario sessions at the current level, or (b) 5 completed game rounds at the current level (whichever comes first).
- **FR-016**: System MUST allow users to choose from multiple avatars with distinct personality characteristics.
- **FR-017**: System MUST ensure the Babbi avatar is friendly, likable, and supportive across sessions.
- **FR-018**: System MUST offer at least one language learning game focused on speaking (e.g., naming an animal shown in an image in the target language).
- **FR-019**: For game rounds, system MUST provide immediate feedback (correct/incorrect) and show the correct target-language answer.
- **FR-020**: System MUST provide user-visible error states for missing microphone permission, speech recognition failure, and network issues.
- **FR-020a**: When microphone permission is denied or unavailable, system MUST offer the “no-mic demo mode” as a recovery path.
- **FR-021**: System MUST not require non-Microsoft hosted third-party services to operate.
- **FR-022**: Feature delivery MUST support iterative phases where an end-to-end mocked experience can be demonstrated before all technical integrations are complete.

### Assumptions, Scope Boundaries, and Dependencies

**Assumptions**:

- This is a demo-focused application; manual validation steps are acceptable as primary verification.
- Users typically have access to a microphone and speakers/headphones, but the app MUST support a “no-mic demo mode”.

**Scope Boundaries (Out of Scope for this feature)**:

- Payments, subscriptions, or monetization.
- Public social sharing, leaderboards, or user-to-user chat.
- Human tutoring/teacher marketplace.
- Fully offline learning (the app may support a mocked demo mode, but offline learning is not a primary requirement).

**Dependencies**:

- An online connection is typically required for AI-driven conversation and voice features (unless running the mocked demo experience).

### Key Entities *(include if feature involves data)*

- **User**: A signed-in person using the app.
- **User Profile**: A user’s stored settings (native language, target language, avatar choice) and preferences.
- **Avatar**: A tutor persona (visual identity + personality traits + coaching style), including Babbi.
- **Language Pair**: The combination of native language and target language for a user.
- **Scenario**: A conversation situation (topic, learning goals, difficulty range).
- **Conversation Session**: A single practice session with a scenario and avatar.
- **Conversation Turn**: One user utterance + Babbi response + optional coaching.
- **Progress Record**: The user’s proficiency indicators and history for a language pair/scenario.
- **Progress Level**: An integer 1–5 that summarizes a user’s progress for a language pair.
- **Game**: A mini-game definition (rules, prompt types).
- **Game Round**: A single game prompt + user answer + evaluation + feedback.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A new user can sign in, set languages, and start a conversation session in under 90 seconds on a mobile device.
- **SC-002**: In a typical session, at least 95% of user turns produce a Babbi response in both text and voice (excluding user-caused issues such as denied microphone permission).
- **SC-003**: At least 90% of users can successfully complete the P1 flow (start scenario → speak → receive response) on their first attempt.
- **SC-004**: Returning users see their saved language pair and avatar choice 100% of the time after signing in.
- **SC-005**: Users can complete one full game round (prompt → spoken answer → feedback) in under 60 seconds.
