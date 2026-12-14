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


## Main Menu rebrand pass

- Updated the existing MainMenu title text from `ZONE / ZERO` to `GALAXY / FIRE 1` in the existing scene YAML.
- Kept the existing MainMenu hierarchy, UI objects, Photon room buttons, panels, and scripts intact.
- `Lobby.unity` remains the existing room-waiting UI (`WAITING FOR PLAYERS`, player count, countdown, room code, cancel); it is not the cinematic front lobby reference.
- Repository tree contains the app icon file `Assets/Branding/GF1_AppIcon_256.png` (7,389 bytes), and Android PlayerSettings already reference its GUID. Exact visual match to the owner-approved emblem has not yet been independently verified.
- No project splash artwork was found in the project branding paths; the approved splash still needs to be imported before Boot can show it.
- Character FBX files are Git LFS pointers; the main character asset pointer declares an 11,476,612-byte object. This confirms a referenced large asset exists in LFS, but does not confirm a Unity import/build or in-game render.


## Boot and splash asset audit

- `Boot.unity` is enabled as the first Android build scene, but its root objects are only `Main Camera`, `GameManager`, and `Directional Light`; there is no Canvas, Image, splash controller, or tap-to-continue UI in the scene.
- Recursive repository asset inventory found `Assets/Branding/GF1_AppIcon_256.png` but no project splash/banner/lobby artwork under the project branding assets. Other PNG/JPG files are game textures, character textures, icons, and third-party demo assets, not the approved splash.
- No Boot scene edits were made: importing an unverified or substitute image would violate the approved-artwork requirement. The exact approved splash image must be present as a binary project asset before a safe scene reference can be added.
- Build settings confirm Boot, UserNameScreen, MainMenu, Lobby, and Arena_01 are enabled; Arena_Test is disabled.
- Unity editor rendering, Android build, and device launch have not been run from this GitHub-only audit, so visual/runtime verification remains outstanding.


## Boot flow and existing multiplayer script review

- Reviewed `BootManager.cs`: its `Start()` immediately calls `SceneManager.LoadScene("UserNameScreen")`. Therefore, even if a splash Canvas were added to the current Boot scene, it would be skipped unless the existing Boot flow is deliberately changed. No runtime change was made during this source-only audit.
- Reviewed `GameManager.cs`: it initializes the state to `Boot`; the state transition method only records/logs state and does not control splash timing.
- Reviewed `MainMenuManager.cs`: existing play/create/join-room buttons and region selector are wired to Photon. Its `WaitAndJoin()` coroutine waits until `PhotonNetwork.IsConnectedAndReady` without a timeout or disconnect/error exit. If connection never becomes ready, that coroutine can wait indefinitely. The create/join-by-code coroutines similarly wait for a connected-to-master state without an explicit timeout/error exit.
- Reviewed `PhotonNetworkManager.cs`: connection and matchmaking callbacks for disconnect, connection success, and room failures are mostly empty or log-only. The code does not currently surface a user-friendly connection failure/retry state in these callbacks.
- These are source-level risks, not proof of a live failure; no Unity compile, Photon connection test, or Android device test has been run. They are recorded as follow-up hardening items rather than changed blindly.
- The exact approved splash image is still absent from the project tree, and the current BootManager flow confirms that a scene-level splash also needs an intentional transition design. Preserve the original gameplay/network systems while addressing this.
