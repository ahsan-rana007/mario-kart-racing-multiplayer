# Mario Kart Racing Multiplayer (Tokyoh ZOOM)

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/mario-kart-racing-multiplayer/)**

A game based on Mario Kart racing, matching the concept, and it's multiplayer. Built in Unity as "Tokyoh ZOOM", it is a kart racer with lobby-based online races, AI opponents for offline play, item-box power-ups and multiple tracks.

## Gameplay / Features

- Online multiplayer kart racing with Photon Fusion networking, lobby, create/join game flow and friends list (Unity Friends service)
- Five race tracks (`Track01`–`Track05`) with checkpoints, lap counting, finish line and end-race results
- Kart driving with drift, boost pads, nitro and AI racers for offline mode
- Item boxes and power-ups including banana and boost items, plus collectible coins
- Kart/driver customisation UI (player, colour and nitro selection) and race HUD
- Launch and lobby scenes, post-processing, skyboxes and a Tokyo-themed soundtrack folder

## Tech Stack

- Unity 2022.3.11f1
- C#
- Photon Fusion multiplayer
- Unity Input System
- Unity Services Friends
- Post Processing package
- TextMesh Pro / uGUI

## Project Structure

- `Assets/Scripts/` — kart controllers, race/lap logic, power-ups, lobby and UI
- `Assets/Scenes/` — `Launch`, `Lobby` and `Track01`–`Track05`
- `Assets/Photon/`, `Assets/RealisticCarControllerV3/` — networking and vehicle systems
- `Assets/Art/`, `Assets/Prefabs/`, `Assets/Audio/` — art, prefabs and audio
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- Multiplayer requires your own Photon Fusion app ID/configuration to run online races.
- No ad IDs were present in the original project files that were scrubbed for this repository.
