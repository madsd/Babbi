# Quickstart: Babbi Conversational Language Learning

Date: 2025-12-12
Feature: [specs/001-language-avatar-chat/spec.md](spec.md)

This quickstart is for local development and demo runs.

## Prerequisites

- .NET SDK 10.0 or later (pinned via `global.json`)
- Azurite started externally (required for Azure Table Storage emulation)
- Azure Speech credentials (optional - enables voice mode; without it, text input mode works)

## Environment Variables

Set these in your shell, `appsettings.Development.json`, or user secrets (do not commit secrets).

### Storage (Azurite)

```
ConnectionStrings__Storage=UseDevelopmentStorage=true
```

Notes:
- Azurite must be started externally before running the app.
- Common Azurite connection string: `UseDevelopmentStorage=true`

### Azure AI Speech (STT/TTS) — Optional

```
AzureSpeech__Key=<your-speech-key>
AzureSpeech__Region=<your-region>
```

Notes:
- Azure Speech enables voice mode with STT (speech-to-text) and TTS (text-to-speech).
- If not configured, the app defaults to text-only mode with typed input and quick phrases.
- Browser-native Web Speech API is used as a fallback when available.

### Microsoft Foundry (LLM) — Future

```
Foundry__ProjectEndpoint=<your-endpoint>
Foundry__ModelDeployment=<model-name>
```

## Run Locally (Aspire)

1) **Start Azurite** (if not already running):
   ```powershell
   azurite --silent --location ./azurite-data --debug ./azurite-debug.log
   ```

2) **From repo root**, run the Aspire AppHost:
   ```powershell
   dotnet run --project src/Babbi.AppHost
   ```

3) **Open the Aspire dashboard** URL printed in the console (e.g., `https://localhost:17269`)

4) **Launch the Web frontend** from the dashboard or directly at `https://localhost:7xxx`

## Phase 0 Demo Notes

- Uses demo login (no external auth required) — enter any display name
- Stubbed Babbi responses (no AI model required yet)
- Voice mode is gated: disabled if Azure Speech is not configured
- Text mode always works with typed input or quick phrase buttons

## Manual Smoke Test (Phase 0)

### User Story 1: Basic Conversation Flow

1. **Demo Login**
   - Navigate to `/login`
   - Enter a display name (e.g., "Test User")
   - Click "Start Learning" → redirected to `/language-setup`

2. **Language Selection**
   - Select French (🇫🇷) or Spanish (🇪🇸)
   - Click "Continue" → redirected to `/scenarios`

3. **Scenario Selection**
   - Browse available scenarios (shows title, description, level badge)
   - Click a scenario card → redirected to `/conversation/{scenarioId}`

4. **Conversation**
   - Verify avatar (Babbi 🐰) displays with pulsing animation
   - **Text mode**: Type a message or tap a quick phrase button
   - Verify:
     - Your message appears in "You:" caption
     - Babbi responds with text in "Babbi:" caption
     - Coaching hints appear (💡 pronunciation tips, suggested phrases)
   - **Voice mode** (if Azure Speech configured):
     - Toggle to Voice mode
     - Tap the microphone button and speak
     - Verify speech is recognized and Babbi responds with audio

5. **Transcript**
   - Tap "📜 Transcript" button
   - Verify drawer slides up showing conversation history
   - Tap outside or ✕ to close

6. **End Session**
   - Tap "End" button → returns to `/scenarios`

### Expected API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/health` | GET | Health check |
| `/api/demo-login` | POST | Create demo session |
| `/api/profile` | GET/PUT | Get/update user profile |
| `/api/scenarios` | GET | List available scenarios |
| `/api/sessions` | POST | Create conversation session |
| `/api/sessions/{id}/turns` | POST | Submit turn, get Babbi response |

### Stubbed Response Behavior

Phase 0 returns predefined responses based on input patterns:
- "hello" / "hi" → Greeting in target language
- "help" → Explanation + suggested phrases
- "repeat" → Repetition of last Babbi message
- Other → Contextual continuation in target language

### User Story 2: Persistence and Progress

1. **Progress Tracking**
   - Complete multiple conversation turns
   - Observe progress badge in conversation header
   - Progress shows: current level, XP bar, turns to next level

2. **Level Advancement**
   - Level 1 → 2: Complete 10 turns
   - Level 2 → 3: Complete 20 turns
   - Level 3 → 4: Complete 30 turns
   - Level 4 → 5: Complete 50 turns
   - When you level up, a "🎉 Level Up!" toast appears

3. **Returning User**
   - Close the app completely
   - Restart with `dotnet run --project src/Babbi.AppHost`
   - Log in with the same display name
   - Verify:
     - Profile restored (language selection remembered)
     - Progress level persisted
     - Scenario list may change based on level

4. **Level-Gated Scenarios**
   - Scenarios have min/max level requirements
   - At level 1, only beginner scenarios appear
   - As you level up, intermediate and advanced scenarios unlock

### Progress API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/progress` | GET | Get all progress for current user |
| `/api/progress/{languagePair}` | GET | Get progress for specific language pair |

### User Story 3: Avatar Selection

1. **Navigate to Avatar Picker**
   - From `/scenarios`, navigate to `/avatars` (add link or type URL directly)
   - Or access during language setup flow

2. **Browse Avatars**
   - Verify 5 avatars are displayed: Babbi 🐰, Pierre 🎩, Sofia 🌻, Max 🎮, Elena 📚
   - Each shows name, emoji, and personality traits
   - Babbi has a "Default" badge

3. **Select Avatar**
   - Tap on an avatar card (e.g., Pierre)
   - Verify:
     - Selection indicator (✓) appears on selected card
     - Preview section shows avatar emoji and personality description

4. **Confirm Selection**
   - Click "Confirm Selection"
   - Verify redirect to `/scenarios`

5. **Avatar in Conversation**
   - Start a new conversation
   - Verify:
     - Selected avatar appears (not default Babbi)
     - Avatar has unique color gradient
     - Name shows in processing indicator ("Pierre is thinking...")
     - Captions use avatar's name

6. **Persona in Responses**
   - Send messages and observe response style:
     - **Pierre**: Sophisticated prefix ("Ah, très bien!")
     - **Sofia**: Enthusiastic prefix ("¡Fantástico!") + encouragement suffix
     - **Max**: Gaming prefix ("Nice combo!", "Level up incoming!")
     - **Elena**: Scholarly prefix ("Excellent progress!", "Linguistically speaking...")

### Avatar API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/avatars` | GET | List available avatars |

### User Story 4: Language Games

1. **Navigate to Games**
   - From `/scenarios` or main navigation, go to `/games`
   - Verify games list shows 2 games: "Animal Picture" 🐾 and "Word Translation" 📝

2. **Play Animal Picture Game**
   - Click "Animal Picture" card
   - Verify:
     - Game loads with animal image or emoji placeholder
     - Native word displayed (e.g., "dog")
     - Target language indicated (e.g., "Say this in French")
     - Input field and "Check" button visible

3. **Submit Answer**
   - Type the translation (e.g., "chien" for dog in French)
   - Click "Check" or press Enter
   - Verify:
     - ✓ Correct: Green checkmark, success feedback
     - ✗ Incorrect: Red X, shows correct answer
     - "Next Prompt" button appears

4. **Continue Playing**
   - Click "Next Prompt" for another round
   - Score counter updates (Correct / Total attempts)
   - Skip button available for unknown words

5. **Play Word Translation Game**
   - Go back to `/games`, select "Word Translation"
   - Same mechanics without image prompt
   - Tests common words: hello, goodbye, please, thank you, etc.

6. **Fuzzy Matching**
   - Minor typos accepted (~25% error tolerance)
   - Accented characters handled (e.g., "cafe" matches "café")

### Game API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/games` | GET | List available games |
| `/api/games/{gameId}/prompt` | GET | Get random prompt for game |
| `/api/games/{gameId}/rounds` | POST | Submit answer, get feedback |
