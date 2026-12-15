# Sky 1917 – A World War I Arcade Shooter

I built **Sky 1917** in Unity 2D as a side-scrolling arcade game set during World War I. You pilot a biplane through waves of enemy aircraft, face a heavy bomber halfway through the flight and take on an armored Zeppelin at the end.

I wanted the final encounter to change as the player makes progress. The Zeppelin has two engines and a command cabin, each with its own health bar. Destroying an engine stops its attack pattern. Once both engines are gone, the cabin fires more often and covers a wider area.

## How I built it

### Flight and controls

[PlayerScript](Scripts/PlayerScript.cs) reads keyboard input through Unity's Input System and applies movement in the 2D physics loop. It limits diagonal speed, keeps the plane inside the play area and tilts the sprite as the pilot climbs or dives.

A dodge gives the player a short burst of speed and 0.4 seconds of protection. The 3.5-second cooldown makes timing important. Shield and twin-fire pickups last seven seconds, and the HUD shows how much time remains.

### Encounter pacing

[FlightGame](Scripts/FlightGame.cs) schedules a four-minute flight. The interval between waves drops from 6.5 to 4.5 seconds. At the two-minute mark, a heavy bomber interrupts the regular waves until the player defeats it.

[EnemyScript](Scripts/EnemyScript.cs) gives fighters, bombers and observers different behaviors. Observers mark the player's position for incoming flak. [FlakScript](Scripts/FlakScript.cs) shows a warning before the hazard becomes active.

### The Zeppelin and the checkpoint

[BossController](Scripts/BossController.cs) tracks damage separately for each section of the airship. Direct hits on a weak point count twice as much as hull hits. The fight ends when all three sections are destroyed.

The game saves the player's score at the start of the encounter. After a defeat, the player can retry the Zeppelin fight with that score or start a new flight from the beginning.

### Presentation

- [ScrollingScript](Scripts/ScrollingScript.cs) recycles three scenery layers at different speeds to create parallax.
- [InkCutout](Shaders/InkCutout.shader) uses an adjustable alpha threshold to keep illustrated sprite edges crisp in Unity's Universal Render Pipeline.
- [FlightUI](Scripts/FlightUI.cs) builds the Russian-language menus, flight progress display, pickup timers and boss health bars at runtime. The music changes for the final encounter and becomes quieter during pauses.

## Controls

| Input | Action |
| --- | --- |
| WASD or arrow keys | Fly |
| Space | Hold to fire |
| Shift | Dodge |
| Escape | Pause or resume |

## Source code

This repository contains the C# gameplay scripts and the custom shader for Unity 6. The project uses the Input System, 2D physics, Unity UI and URP. The Unity scene, prefabs, artwork, fonts and audio are excluded. Running the game requires the full Unity project.

I’d welcome feedback on the pacing of the flight and the difficulty of the final encounter.
