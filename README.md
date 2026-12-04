# Unity Poker Game

A two-player Texas Hold'em-style poker prototype developed as a university C# and Unity project. This is separate from the Poker Portfolio UI design project.

## Features
- Card deck creation, shuffling and dealing.
- Five-card hand evaluation, comparison and best-hand selection.
- Flop, turn, river and showdown stages.
- Player state, betting, calling, pot and winner logic.
- Unity UI controls for demonstrating round progression.

This is an educational prototype, not a complete poker rules engine or real-money gambling application.

## Running
1. Open the project folder in Unity Hub using Unity 6000.4.0f1.
2. Allow Unity to restore the packages listed in Packages/manifest.json.
3. Open Assets/Scenes/SampleScene.unity and enter Play mode.

## Structure
- Assets/Scipts/Core: poker rules and data models (original folder spelling retained).
- Assets/Scipts/Managers: Unity UI and game interaction.
- Assets/Scenes: main game scene.
- Packages and ProjectSettings: Unity dependencies and settings.

## Review status and attribution
Original game logic and scene retained. Unused TextMesh Pro Examples & Extras removed; no references to those example assets were found in the retained serialized files by the static GUID check. Essential TextMesh Pro resources and their existing attribution files are retained for private review; redistribution permissions must be checked before making this repository public. Unity Cloud project and organization identifiers have been cleared from the review copy. The project has not been compiled or run after these changes. Confirm individual contributions, AI assistance (if applicable), and course publication permissions before public release.
