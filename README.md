# 🚂 Magnet Train — Unity 2D Arcade Game

Magnet Train is a 2D arcade score-chaser built with Unity and C#. Drive a magnet-equipped locomotive through a scrapyard, collect bolts, and bring them to the delivery station before time runs out.

A heavier load slows the train down, but larger deliveries earn more points. Small deliveries buy you extra time. The challenge is deciding when to keep collecting and when to head back.

## 🧠 Project Story — What I Practiced & Learned

The game began with a simple loop: drive, collect scrap, and deliver it. In playtesting, random spawn positions changed the route, but the trips still felt similar. Adding a directional magnet made positioning and facing matter. Lining up several bolts before activating the magnet gave the player another reason to approach the same area differently.

On the implementation side, I worked through how 2D triggers, cargo slots, and DOTween animations interact. Reaching the delivery station before a pickup animation finished helped me distinguish a reserved slot from cargo that is ready to deliver. Contact pickups and magnet pulls now use the same collection method.

## 🎮 Gameplay Overview

- Drive with the on-screen joystick. The train turns toward the direction of movement.
- Collect bolts by touching them or by pressing the magnet button when targets are in its field.
- Carry up to six bolts. The heavier the load, the slower the train moves.
- Deliver all six bolts from the current group to spawn the next group. You can make several trips.
- Beat your personal best before time runs out.

| Bolts per delivery | Points | Extra time |
| ---: | ---: | ---: |
| 1 | 1 | +3 s |
| 2 | 2 | +1 s |
| 3 | 4 | — |
| 4 | 6 | — |
| 5 | 8 | — |
| 6 | 11 | — |

## ⚙️ Features & Systems

- **Directional magnet** — The radar shows the field and marks eligible bolts. A successful pull starts a 10-second cooldown.
- **Pickup and delivery** — Pickups reserve cargo slots as the animation begins. A bolt becomes ready for delivery when it reaches its slot.
- **Timer and scoring** — The HUD shows the remaining time, cargo count, and score. The end-of-run screen shows your score and your local best, stored with Unity's PlayerPrefs.

## 🔍 Code Highlights

| System | Source | What to look for |
| --- | --- | --- |
| Game flow | [GameDirector.cs](Assets/Project/Scripts/Manager/GameDirector.cs) | Starting, ending, and restarting a run |
| Train movement | [TrainMovement.cs](Assets/Project/Scripts/Element/TrainMovement.cs) | Movement, turning, and speed under load |
| Cargo slots | [CollectableSlots.cs](Assets/Project/Scripts/Element/CollectableSlots.cs) | Shared pickup method, slot reservation, and arrival animation |
| Magnet and radar | [DirectionalMagnet.cs](Assets/Project/Scripts/Element/DirectionalMagnet.cs), [MagnetRadarView.cs](Assets/Project/Scripts/Element/MagnetRadarView.cs) | Target selection, cooldown, and the visible magnet field |
| Delivery and spawning | [DeliveryZone.cs](Assets/Project/Scripts/Element/DeliveryZone.cs), [CollectableSpawner.cs](Assets/Project/Scripts/Element/CollectableSpawner.cs) | Delivery animation and when the next group spawns |
| Points and time | [PointManager.cs](Assets/Project/Scripts/Manager/PointManager.cs), [TimerManager.cs](Assets/Project/Scripts/Manager/TimerManager.cs) | Delivery rewards, time bonuses, and best-score persistence |

## 🛠️ Open in Unity

1. Clone or download the repository.
2. Add the project folder in Unity Hub and open it with **Unity 2022.3.62f3**.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**.

**Built with** Unity, C#, Unity Input System, TextMesh Pro, and DOTween.
