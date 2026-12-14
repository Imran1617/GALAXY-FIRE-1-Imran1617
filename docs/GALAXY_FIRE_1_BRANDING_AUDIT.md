# GALAXY FIRE 1 — Branding audit

Audit date: 2026-12-14  
Working branch: `galaxy-fire-1-branding-audit`  
Base project: existing Zone Zero-derived Unity project. No rebuild or replacement project.

## Verified in repository

- Unity editor version: 2022.3.62f3.
- Product name: `GALAXY FIRE 1`.
- Company name: `Shahzaib Malik`.
- Android application ID: `com.shahzaibmalik.galaxyfire1`.
- Android launcher icon slots point to `Assets/Branding/GF1_AppIcon_256.png` (GUID `a6f7d3c94e2b4a1e9c8d7f6a5b4c3d21`).
- Enabled build scenes: Boot, UserNameScreen, MainMenu, Lobby, Arena_01. Arena_Test is disabled.
- Existing character assets and animation folders are present in the repository, including `Assets/_Project/Charecter/character.fbx` and the `Assets/Game/Animations` tree.
- Existing multiplayer scripts use Photon PUN. Voice-chat controller is conditional on `PHOTON_VOICE` and explicitly requires Photon Voice 2 SDK plus a configured Voice App ID.

## Branding gaps found

1. The Boot scene inspected from source currently contains a camera, directional light, and GameManager only. No cinematic splash artwork or tap-to-continue UI was found in that scene.
2. The imported Android icon file is assigned in settings, but its pixels have not yet been verified against the owner's approved original emblem. Keep it unchanged until that visual match is confirmed.
3. The approved lobby artwork is a visual target, not proof that the Unity Lobby/MainMenu scenes already match it. Those scenes need visual review in Unity.
4. Developer/company metadata is already set to Shahzaib Malik. Visible in-game credit still needs scene-level visual verification.

## Safe changes in this branch

- Corrected the README so it accurately records the current Android icon assignment and the missing Boot splash implementation.
- Added this audit record. No existing scenes, character assets, gameplay scripts, or original files were deleted or overwritten.

## Next verification gates

- Confirm the existing icon file matches the approved original emblem.
- Import the exact approved cinematic splash image and wire it into Boot only after the original image bytes are available in the repository.
- Review MainMenu and Lobby in Unity against the approved lobby reference; preserve existing characters and scene structure.
- Build and run on Android before declaring branding complete.
