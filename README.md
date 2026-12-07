# Tunnel Drilling

A first-person subterranean survival game built for a MiniJam 255:Trains Game Jam. You operate a heavy tunnel-boring rig carving a passage through a mountain for a future railway—while trying not to get eaten alive by giant underground worms drawn to your machine's vibrations.

## About the Game

Deep beneath the mountain, your drill is the only thing between you and the dark. Moving forward generates heat and vibrations that awaken massive subterranean worms. To survive the journey and reach the target distance, you must constantly balance the rig's internal environment—managing **temperature**, **pressure**, and **humidity**—while tracking and fending off approaching threats on your sonar radar.

## Screenshots
*Start Screen*
<img width="1919" height="1079" alt="image" src="https://github.com/user-attachments/assets/8bcb0bae-7f3f-4177-b1fa-9be514b7ce1a" />

*Gameplay*
<img width="800" height="450" alt="Gameplay" src="https://github.com/user-attachments/assets/2a31aa83-5ca6-4a69-8123-b6155dda72dd" />



## Core Mechanics

* **Throttle Lever (Speed 0–3):** Controls your drilling speed. Higher gears cover distance faster, but rapidly increase drill temperature and drop internal pressure.
* **Water Valve:** Sprays coolant onto the drill to bring down dangerous temperatures, at the cost of raising cabin humidity—which attracts more worms to your location.
* **Steam Rope:** Pull and hold to release high-pressure steam around the hull, damaging worms inside the red attack perimeter while driving up internal pressure and heat.
* **360° Sonar Radar:** Sweeps the surrounding rock to reveal approaching worms. Keep an eye on the red attack ring to time your steam bursts.
* **Hull & Boiler Management:**
  * **Temperature:** Exceeding `100°C` causes continuous hull damage.
  * **Pressure:** Reaching `100%` triggers a fatal boiler explosion.
  * **Hull Integrity (HP):** Depleted by overheating or worm attacks.

## Controls

| Action | Input |
| :--- | :--- |
| **Move Inside Cabin** | `W` `A` `S` `D` |
| **Look Around** | `Mouse` |
| **Operate Levers / Valves / Rope** | `Left Click (Hold & Drag)` |
| **Inspect Control / Gauge Info** | `Inspect Key` `F` |

## How to Play

### Option 1: Play the Release Build (Windows)
1. Go to the **[Releases](../../releases)** page and download the **`v1.0.0`** `.zip` archive.
2. Extract the entire archive into a folder (make sure to keep the `data_*` folder in the same directory as the executable).
3. Run the `.exe` file directly to play.

### Option 2: Run from Source
1. Install **Godot Engine 4.7.2 Stable Mono (C# / .NET support)**.
2. Clone or download this repository.
3. Open `project.godot` in Godot 4.7.2 Mono, build the C# solution, and run the main scene (`miner.tscn`) in debug mode.

## Credits

* **Programming:** [Buraka12](https://github.com/Buraka12) & [Metehan-07](https://github.com/Metehan-07)
* **3D Models:** [Metehan-07](https://github.com/Metehan-07)
* **Textures:** [ambientCG.com](https://ambientcg.com)
* **Sound Effects (SFX):** [freesound.org](https://freesound.org)
