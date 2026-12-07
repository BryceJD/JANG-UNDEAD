# Jang Undead

A pixel-art Western shooting gallery. Jang crouches behind cover in a graveyard while zombies climb out of eleven graves and shoot back. Stand up to shoot, duck to stay safe, and see how many you can put back in the ground.

Made in Unity 6 (6000.0.32f1, 2D, Universal Render Pipeline).

## How to play

| Key | What it does |
| --- | --- |
| W | Stand up |
| S | Crouch behind cover |
| Left click | Shoot (one click, one shot) |
| R | Reload |
| Esc or P | Pause |

- Jang can only be hit while he is out of cover, and can only shoot while standing.
- The revolver holds six bullets. It reloads by itself when empty; R reloads early. Either way Jang ducks for three seconds.
- Each zombie is worth one point and a coin. Zombies rise and shoot faster as the score climbs, up to 50 kills.
- The best score is kept on the device and shown on the menu and the game-over screen.

## Open it in Unity

1. Install Unity **6000.0.32f1** from Unity Hub.
2. Open this folder as a project.
3. Open `Assets/Scenes/MainMenuScene.unity` and press Play.

## Make the browser build

The build needs the **Web** module for the editor (Unity Hub > Installs > Add modules).

- In the editor: **Build > WebGL (itch.io)**.
- From a terminal, in this folder:

  ```
  Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod WebGLBuild.Build -logFile -
  ```

The build is written to `Builds/WebGL`. To try it, serve that folder and open the address in a browser:

```
cd Builds/WebGL
python3 -m http.server 8000
```

For itch.io, zip the contents of `Builds/WebGL`, upload it as an HTML game, and set the embed size to 960 x 540.

## Where things are

| Path | What is in it |
| --- | --- |
| `Assets/Scenes/MainMenuScene.unity` | Menu, controls and credits |
| `Assets/Scenes/SampleScene.unity` | The game |
| `Assets/Scripts` | All game code |
| `Assets/Editor/WebGLBuild.cs` | The browser build script |
| `Assets/Prefabs/Zombie.prefab` | The zombie |
| `Assets/Audio`, `Assets/Sprites`, `Assets/Animations` | Sound, art and animation |

## Numbers to tune

All of these are fields in the Inspector.

| What | Where | Value |
| --- | --- | --- |
| Jang's health | `Player` > Health > Max Player Health | 20 |
| Damage per zombie shot | `Zombie.prefab` > Zombie > Damage | 1 |
| Time between zombie shots | `Zombie.prefab` > Zombie > Min / Max Shoot Delay | 1 to 5 s |
| Time between new zombies | `ZombieSpawner` > Min / Max Respawn Time | 1 to 5 s |
| Hardest the game gets | `ZombieSpawner` > Difficulty ramp | at 50 kills: a zombie every 0.5 to 2 s, shots twice as often |
| Music volume | `Music` > Audio Source > Volume | 0.4 |

## Credits

See [CREDITS.md](CREDITS.md) for the team, the music and sound credits, and the sources that still need confirming.
