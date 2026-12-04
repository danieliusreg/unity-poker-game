# Unity Poker Game

A two-player Texas Hold'em-style poker game prototype developed as university coursework using C# and Unity. Play against a computer-controlled opponent using virtual chips. This is separate from the Poker Portfolio UI design project.

## Features
- Card deck creation, shuffling and dealing.
- Poker hand evaluation, comparison and best-hand selection.
- Flop, turn, river and showdown stages.
- Betting, calling, checking, folding and pot distribution.
- Computer-controlled opponent and round history.
- Custom card, card-back and chip graphics created by the author.
- Graphical Unity UI with player balances, game status and round controls.

## Gameplay screenshots

### Starting a round
![Starting a new round](Sceenshots/gameplay.png)

### Showdown
![Winning a hand at showdown](Sceenshots/showdown.png)

### Opponent folds
![Winning after the opponent folds](Sceenshots/gameplay1.png)

## Running
1. Open the project folder in Unity Hub using Unity 6000.4.0f1 (Unity 6.4).
2. Allow Unity to restore the packages listed in `Packages/manifest.json`.
3. Open `Assets/Scenes/SampleScene.unity` and enter Play mode.
4. Click **NEW GAME** to begin; use **NEW ROUND** after the round ends.

## Project structure
- `Assets/Scipts/Core/`: poker logic and data models (original folder spelling retained).
- `Assets/Scipts/Managers/`: game interaction and UI management.
- `Assets/Scipts/UI/`: card presentation.
- `Assets/Images/`: original card and chip graphics and card prefab.
- `Assets/Scenes/`: main game scene.
- `Packages/` and `ProjectSettings/`: Unity dependencies and settings.

## Verification and attribution
The author manually tested the cleaned final graphical version in Unity 6000.4.0f1, including starting a game, betting, completing rounds, showdown and an opponent fold. The Console showed no errors or warnings in the supplied test screenshot. This is a manual smoke test, not exhaustive poker rules testing.

The card and chip artwork was created by the author. Unity and TextMesh Pro resources are third-party components; their existing attribution files are retained where applicable. Unused demonstration assets were removed from the review copy. Redistribution permissions for retained third-party resources and any course-specific restrictions must be confirmed before public release. The project is educational and uses simulated chips only; it is not a real-money gambling application.
