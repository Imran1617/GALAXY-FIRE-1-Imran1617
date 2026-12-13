# GALAXY FIRE 1 — Character & Lobby Implementation Checkpoint

## Approved direction
- Keep the existing Unity project (Unity 2022.3.62f3); do not migrate to Godot.
- Visual target: original Free Fire-style 3D characters, optimized for Android, not a photorealistic PUBG target.
- Approved lobby composition: Aariz Storm, Alina Quake, Mikael Rook; Login / Create Account / Play as Guest; Battle Royale and Clash Squad 4v4; Lion Island, Sunfall, Shadowland; Start Battle; developer credit Shahzaib Malik.
- The approved lobby image is a design reference only, not proof of an implemented game scene.

## Verified repository state (main at b6211a06e896c3892ead5d577ad9135bb4111f24)
- Unity version: 2022.3.62f3.
- Existing scenes include MainMenu, Lobby, Arena_01, Arena_Test, Boot and UserNameScreen.
- Existing character candidates:
  - Assets/_Project/Charecter/character.fbx — Git LFS object, 114,766,128 bytes. Its Unity importer maps a Mixamo humanoid skeleton and references body/head diffuse, normal, gloss/specular and emissive textures.
  - Assets/Game/Models/Player/Explorer_YT_Character.fbx — Git LFS object, 1,899,148 bytes. Its importer references separate Body, Boots, Bottom, Eyes, Hair, Head and Top materials; texture assets are present in the project.
- Assets/Resources/PlayerArmature.prefab references the 114 MB character FBX.
- Assets/_Project/Prefabs/Player/Player.prefab contains a visible Cube child; it must not be mistaken for a finished realistic character.
- The existing MainMenu scene is the current menu, while Lobby is a matchmaking-room scene. The approved cinematic character lobby is not yet verified as implemented.
- Photon PUN is present. GF1VoiceChatController.cs is guarded by PHOTON_VOICE, but Packages/manifest.json and packages-lock.json do not list Photon Voice 2. A Voice App ID is present in PhotonServerSettings; this alone does not activate voice chat.
- The current main branch tree has no .github/workflows Android build workflow. An Android build pipeline must be restored/recreated and verified separately; no APK is currently verified by this checkpoint.
- Supabase project alyzpwzhsfdfzcvburlp was inspected read-only. Existing matchmaking/game tables, migrations and active gf1-matchmaking-gateway function are preserved. No database or function changes were made.

## Next implementation sequence
1. Open/render both existing character candidates in Unity and compare face, rig, materials, textures, scale and Android cost before selecting one. Do not duplicate or replace a model before this check.
2. Build a dedicated 3D lobby showcase using the approved character identities and composition; do not label a static mockup as an in-game screenshot.
3. Integrate the selected character prefab into gameplay only after the preview and animation checks pass.
4. Add/import Photon Voice 2 legitimately, then test room joining, microphone permission, transmit and remote playback; an App ID by itself is not a voice implementation.
5. Restore an Android build workflow and verify a real APK on device before any deployment.

## Safety / preservation
- This work is isolated on branch `gf1-freefire-style-character-work`, created from `gf1-backup-before-gameplay-fix-20261214`.
- Do not change main or Supabase until the corresponding step has been reviewed and verified.
- No source assets, scenes, Supabase schema, policies or functions were changed by this checkpoint.
