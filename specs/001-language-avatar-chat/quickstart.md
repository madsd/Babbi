# Quickstart: Babbi Conversational Language Learning

Date: 2025-12-12
Feature: [specs/001-language-avatar-chat/spec.md](spec.md)

This quickstart is for local development and demo runs.

## Prerequisites

- .NET SDK (latest stable; ensure `global.json` matches)
- Azurite started externally (required for local Azure Storage emulation)
- Azure credentials (optional for text-only Phase 0 via no-mic demo mode; required for Phase 0 voice mode and Phase 1+ when using Foundry/Speech)

## Environment Variables

Set these in your shell or a local secrets store (do not commit secrets).

### Storage (Azurite)

- `ConnectionStrings__Storage`: Azurite connection string

Notes:
- Azurite is started externally. This repo only consumes a connection string.
- Common Azurite connection string: `UseDevelopmentStorage=true`

### Azure AI Speech (STT/TTS)

- `AzureSpeech__Key`: Speech resource key
- `AzureSpeech__Region`: Speech resource region

Notes:
- Phase 0 voice mode requires Azure AI Speech STT/TTS.
- If Speech is not configured (or mic permission is denied), use “no-mic demo mode”.

### Microsoft Foundry (LLM)

- `Foundry__ProjectEndpoint`: Foundry project endpoint
- `Foundry__ModelDeployment`: Deployed model name (e.g., `gpt-5-mini`)

### Auth (Phase 1+)

- `Entra__TenantId`
- `Entra__ClientId`

## Run Locally (Aspire)

1) Ensure Azurite is running (external)

2) From repo root, run the Aspire AppHost:

- `dotnet run --project src/Babbi.AppHost`

3) Open the Aspire dashboard URL printed in the console and launch the Web frontend.

## Phase 0 Demo Notes

- Phase 0 uses demo login (mock/local) so you can run without Entra ID setup.
- If microphone permission is unavailable, use “no-mic demo mode”.

## Manual Smoke (Phase 0)

- Sign in using demo login
- Select English–French
- Start a beginner scenario
- Speak a simple phrase and verify:
  - user captions appear
  - Babbi responds in text and voice
- Open transcript drawer/modal and confirm previous turn is visible
- Complete one mini-game round and verify immediate feedback
