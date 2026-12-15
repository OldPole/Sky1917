# Sky 1917 – A World War I Arcade Shooter

I built **Sky 1917** in Unity 2D as a side-scrolling arcade game set during World War I. You pilot a biplane through waves of enemy aircraft, face a heavy bomber halfway through the flight and take on an armored Zeppelin at the end.

I wanted the final encounter to change as the player makes progress. The Zeppelin has two engines and a command cabin, each with its own health bar. Destroying an engine stops its attack pattern. Once both engines are gone, the cabin fires more often and covers a wider area.

## Run in Unity

1. Clone this repository or download and extract the ZIP from GitHub.
2. In Unity Hub, choose **Add project from disk** and select the folder containing **Assets**, **Packages** and **ProjectSettings**.
3. Open it with **Unity 6000.6.5f1**. The first import requires internet access to download Unity packages.
4. The main scene should open on the first import. If you see an empty scene, choose **Game → Open Main Scene** or open [Sky1917.unity](Assets/Scenes/Sky1917.unity) in the Project window.
5. Press **Play** and select **Играть** to start a flight. The in-game interface is in Russian.

## How I built it

### Flight and controls

[PlayerScript](Assets/Frontline/Scripts/PlayerScript.cs) reads keyboard input through Unity's Input System and applies movement in the 2D physics loop. It limits diagonal speed, keeps the plane inside the play area and tilts the sprite as the pilot climbs or dives.

A dodge gives the player a short burst of speed and 0.4 seconds of protection. The 3.5-second cooldown makes timing important. Shield and twin-fire pickups last seven seconds, and the HUD shows how much time remains.

### Encounter pacing

[FlightGame](Assets/Frontline/Scripts/FlightGame.cs) schedules a four-minute flight. The interval between waves drops from 6.5 to 4.5 seconds. At the two-minute mark, a heavy bomber interrupts the regular waves until the player defeats it.

[EnemyScript](Assets/Frontline/Scripts/EnemyScript.cs) gives fighters, bombers and observers different behaviors. Observers mark the player's position for incoming flak. [FlakScript](Assets/Frontline/Scripts/FlakScript.cs) shows a warning before the hazard becomes active.

### The Zeppelin and the checkpoint

[BossController](Assets/Frontline/Scripts/BossController.cs) tracks damage separately for each section of the airship. Direct hits on a weak point count twice as much as hull hits. The fight ends when all three sections are destroyed.

The game saves the player's score at the start of the encounter. After a defeat, the player can retry the Zeppelin fight with that score or start a new flight from the beginning.

### Presentation

- [ScrollingScript](Assets/Frontline/Scripts/ScrollingScript.cs) recycles three scenery layers at different speeds to create parallax.
- [InkCutout](Assets/Frontline/Shaders/InkCutout.shader) uses an adjustable alpha threshold to keep illustrated sprite edges crisp in Unity's Universal Render Pipeline.
- [FlightUI](Assets/Frontline/Scripts/FlightUI.cs) builds the Russian-language menus, flight progress display, pickup timers and boss health bars at runtime. The music changes for the final encounter and becomes quieter during pauses.

## Controls

| Input | Action |
| --- | --- |
| WASD or arrow keys | Fly |
| Space | Hold to fire |
| Shift | Dodge |
| Escape | Pause or resume |

## Project structure

[Assets/Frontline](Assets/Frontline) contains the scripts, prefabs, artwork, shader, fonts and [audio credits](Assets/Frontline/Audio/AudioCredits.txt). The game uses Unity's Input System, 2D physics, Unity UI and the Universal Render Pipeline. See [Packages/manifest.json](Packages/manifest.json) for the package versions.

I’d welcome feedback on the pacing of the flight and the difficulty of the final encounter.
