# Data Model: Babbi Conversational Language Learning

Date: 2025-12-12

This document describes entities and relationships at a logical level, with implementation notes tailored to Azure Storage Tables/Blobs.

## Entities

### UserProfile
Represents a user’s persisted configuration.

Fields:
- userId (string)
- displayName (string)
- nativeLanguage (enum: `en`, `fr`, `es` for MVP)
- targetLanguage (enum: `fr`, `es` for MVP)
- avatarId (string)
- createdAt (timestamp)
- updatedAt (timestamp)

Validation:
- nativeLanguage/targetLanguage must be one of the allowed pairs for MVP (English–French, English–Spanish).

Storage (Table):
- PartitionKey: userId
- RowKey: `profile`

### Avatar
Defines an avatar persona + visual configuration.

Fields:
- avatarId (string)
- name (string) (e.g., “Babbi”)
- personalityTraits (string list)
- isDefault (bool)

Notes:
- For MVP, avatars can be shipped as app configuration (static JSON) and not persisted.

### Scenario
Conversation situation definition.

Fields:
- scenarioId (string)
- title (string)
- description (string)
- minLevel (int 1–5)
- maxLevel (int 1–5)
- languagePairSupport (list of pairs)

Notes:
- For MVP, scenarios can be shipped as app configuration (static JSON) and not persisted.

### ConversationSession
One practice session.

Fields:
- sessionId (string)
- userId (string)
- scenarioId (string)
- avatarId (string)
- nativeLanguage (enum)
- targetLanguage (enum)
- startedAt (timestamp)
- endedAt (timestamp?)
- mode (enum: `voice`, `no-mic-demo`)

Storage (Table):
- PartitionKey: userId
- RowKey: `session:{sessionId}`

### ConversationTurn
One user utterance + Babbi response + coaching.

Fields:
- sessionId (string)
- turnId (string)
- createdAt (timestamp)
- userText (string)
- userLanguage (enum)
- babbiText (string)
- babbiLanguage (enum)
- coaching (object)
  - pronunciationHints (string list)
  - suggestedPhrases (string list)
  - explanation (string)

Storage (Table):
- PartitionKey: sessionId
- RowKey: `turn:{turnId}`

### Progress
Represents progress per user and language pair.

Fields:
- userId (string)
- languagePair (enum: `en-fr`, `en-es`)
- level (int 1–5)
- updatedAt (timestamp)

Storage (Table):
- PartitionKey: userId
- RowKey: `progress:{languagePair}`

### GameRound
One mini-game prompt + evaluation.

Fields:
- roundId (string)
- userId (string)
- gameId (string)
- promptType (enum: `animal-picture`, `native-word`)
- promptValue (string) (e.g., image id or word)
- expectedAnswer (string)
- userAnswerText (string)
- isCorrect (bool)
- feedbackText (string)
- createdAt (timestamp)

Storage (Table):
- PartitionKey: userId
- RowKey: `gameRound:{roundId}`

## Blob Storage

Optional blobs (future phases):
- Avatar media (images, animations)
- Optional captured audio (if we later store user/babbi audio)

## Relationships

- UserProfile (1) → (many) ConversationSession
- ConversationSession (1) → (many) ConversationTurn
- UserProfile (1) → (many) Progress (per language pair)
- UserProfile (1) → (many) GameRound
