# Prasanko

A small pixel-art farm with one curious pig. Mud slows it down, and its hooves stay dirty after it walks back onto the grass.

![The pig walks through mud and keeps its dark hooves](docs/media/mud.webp)

**Unity 2019.4.2f1 · C# · January 2021** · [Download for Windows](../../releases/tag/windows-build)

## About

*Prasiatko* is Slovak for a piglet. This is the oldest Unity project I still have, and it's a study in getting one character and one place to feel right: four-way walking animations, solid fences, animated water and a camera that stops at the edge of the map.

| | |
|---|---|
| ![Southwest pen](docs/media/play-southwest.png) | ![East lake](docs/media/play-east-shore.png) |
| One of three muddy pens | The lake along the edge of the farm |

## Controls

<kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> or the arrow keys to walk.

## Videos

GitHub can't play larger videos in the browser. Open one and choose **View raw** to download it.

| Video | Length | What it shows |
|---|---|---|
| [Mud and the lake](docs/videos/01-east-mud-and-lake.mp4) | 0:18 | Speed and hooves changing in the mud |
| [Three pens](docs/videos/02-three-pens-and-shore.mp4) | 0:33 | A walk around the farm |
| [Unity editor tour](docs/videos/03-unity-edit-mode.mp4) | 1:25 | Tiles, collisions, camera and animations |
| [Code tour](docs/videos/04-movement-and-mud-source.mp4) | 0:40 | Movement and mud |

The game has no audio, so the videos are silent.

## Pixel art

| | |
|---|---|
| ![Clean pig](docs/media/art/clean-d3.png) | ![Muddy pig](docs/media/art/muddy-d3.png) |
| Clean | Muddy |

![Farm tiles](docs/media/art/farmTileset.png)

## Inside Unity

| | |
|---|---|
| ![The whole farm](docs/media/edit-farm.png) | ![Tile palette](docs/media/edit-palette.png) |
| The whole farm in the editor | Painting with the tile palette |

## Code worth a look

- [`MudSpriteChange.cs`](Project/Assets/Scripts/MudSpriteChange.cs#L5-L30): mud halves the speed and swaps the pig.
- [`PlayerMovement.cs`](Project/Assets/Scripts/PlayerMovement.cs#L8-L38): movement and facing.

There are really two pigs, a clean one and a muddy one, walking on top of each other.

<details>
<summary><b>How it fits together</b></summary>

```mermaid
flowchart LR
    Build["Fresh Windows player"] --> Game["Game.unity"]
    Game --> Grid["Rooms / Farm"]
    Game --> Pair["Players"]
    Game --> Cam["Cameras"]
    Keys["WASD or arrows"] --> Input["Horizontal / Vertical axes"]
    Input --> Clean["Prasanko / PlayerMovement"]
    Input --> Muddy["PrasankoMud / PlayerMovement1"]
    Pair --> Clean
    Pair --> Muddy
    Clean --> CleanRig["Clean Rigidbody2D and Animator"]
    Muddy --> MudRig["Muddy Rigidbody2D and Animator"]
    Grid --> Tiles["BaseBot, BaseTop, Top (Collision), Borders"]
    Tiles --> Solid["Composite colliders for fences and shoreline"]
    Solid --> CleanRig
    Solid --> MudRig
    Grid --> Trigger["11 mud polygons / MudSpriteChange"]
    CleanRig -->|"Player collider enters or exits"| Trigger
    Trigger -->|"5 or 2.5 units/s and renderer visibility"| Clean
    Trigger -->|"5 or 2.5 units/s and renderer visibility"| Muddy
    Cam --> VCam["FarmCam with Cinemachine Framing Transposer"]
    CleanRig -->|"Follow"| VCam
    Grid -->|"Farm polygon confines screen edges"| VCam
    VCam --> Main["Main Camera / Cinemachine Brain"]
    Main --> Image["Output with vignette and color grading"]
```

</details>

## Open the project

1. Clone with [Git LFS](https://git-lfs.com) installed.
2. Open the `Project` folder in Unity **2019.4.2f1**.
3. Open `Assets/Scenes/Game.unity` and press Play.
4. To build it, first add that scene in **File → Build Settings**. The saved scene list is empty.

**Third-party package:** Unity 2D Extras.

<sub>Restored from two dated 2021 backups. See [project history](docs/HISTORY.md).</sub>
