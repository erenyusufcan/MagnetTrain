# 🚂 Magnet Train

**Collect bolts. Manage your cargo. Beat the clock.**

Magnet Train is a top-down 2D arcade game built with Unity and C#. Drive a magnet-equipped locomotive around a scrapyard, collect bolts, and deliver them to the station. Starting with 60 seconds, your goal is to achieve the highest score possible before time runs out.

🎮 [**Play on itch.io**](https://canyusuferen.itch.io/magnet-train)

`Unity 2022.3.62f3` · `C#` · `2D Arcade` · `Mobile-first`

---

## 🎮 Gameplay

The core mechanic is a trade-off between **speed, time, and score**.

- Carry up to six bolts. Each bolt reduces the train's movement speed by 10% of its base speed.
- Deliver small loads to stay mobile and gain extra time, or carry larger loads to earn more points per bolt.
- Collect bolts through direct contact or activate the directional magnet to pick up multiple bolts at once.
- A successful magnet activation starts a 10-second cooldown.
- Once all six bolts in the current batch have been delivered, a new batch spawns at randomized grid positions.

### 🏆 Delivery Rewards

| 🔩 Bolts delivered at once | ⭐ Points | ⏱️ Time bonus |
| :---: | :---: | :---: |
| 1 | +1 | +3s |
| 2 | +2 | +1s |
| 3 | +4 | — |
| 4 | +6 | — |
| 5 | +8 | — |
| 6 | +11 | — |

A full delivery awards 11 points instead of the 6 points earned from six single-bolt deliveries. However, a fully loaded train moves at only 40% of its base speed. The player must decide when to return to the station and when to keep collecting.

<p align="center">
  <img src="Assets/Project/Art/HurdaYard/Menus/RulesBackground-v2.png" width="300" alt="Magnet Train rules, delivery rewards and magnet cooldown">
</p>

---

## ⚙️ Technical Highlights

### 🧲 Directional Magnet

The magnet uses a `PolygonCollider2D` and filtered physics overlap queries to detect eligible bolts within a directional field. Targets are highlighted, sorted by distance, and limited to the train's available cargo slots. A procedurally generated mesh and `LineRenderer` components visualize the same field, including its cooldown feedback.

[DirectionalMagnet.cs](Assets/Project/Scripts/Element/DirectionalMagnet.cs) · [MagnetRadarView.cs](Assets/Project/Scripts/Element/MagnetRadarView.cs)

---

## 🤖 Development Approach

Magnet Train is my first completed AI-assisted game development project, built upon the Unity and C# foundations I established while developing my previous project, [Bitten](https://github.com/erenyusufcan/Bitten).

The development process focused on combining AI-assisted implementation with software engineering principles, system design, technical decision-making, and maintainable architecture.

Rather than using AI solely to generate code, the project served as an opportunity to explore how AI-generated solutions can be evaluated, understood, adapted, and integrated into a structured development workflow.

The primary objective was to improve both development efficiency and technical competency while delivering a complete, playable game.

### 📦 Shared Collection and Delivery System

Contact pickups and magnet pickups share a single `TryCollect()` method. Slots are reserved before pickup animations begin to prevent duplicate collection and overfilling. A separate delivery-ready state ensures that cargo reaches its slot before unloading. Delivery rewards are calculated once per group, while DOTween and quadratic Bézier curves animate the bolts into the station.

[CollectableSlots.cs](Assets/Project/Scripts/Element/CollectableSlots.cs) · [DeliveryZone.cs](Assets/Project/Scripts/Element/DeliveryZone.cs)

### 🧩 Gameplay Architecture

Gameplay elements, managers, and UI components are organized into separate script groups. `GameDirector` coordinates run resets, while dedicated systems handle Rigidbody2D movement, cargo-dependent speed, grid-based spawning, scoring, timing, and local best-score persistence using `PlayerPrefs`.

[GameDirector.cs](Assets/Project/Scripts/Manager/GameDirector.cs) · [TrainMovement.cs](Assets/Project/Scripts/Element/TrainMovement.cs) · [CollectableSpawner.cs](Assets/Project/Scripts/Element/CollectableSpawner.cs) · [PointManager.cs](Assets/Project/Scripts/Manager/PointManager.cs) · [TimerManager.cs](Assets/Project/Scripts/Manager/TimerManager.cs)

---

## 🕹️ Controls

| Input | Action |
| --- | --- |
| On-screen joystick / WASD / Arrow keys | Move and turn |
| Magnet button | Collect eligible bolts within the magnet's field |

---

## 🛠️ Built With

- Unity 2022.3.62f3
- C#
- Unity 2D Physics
- Universal Render Pipeline (URP)
- Unity Input System
- DOTween
- TextMesh Pro

---

## ▶️ Run Locally

1. Clone or download this repository.
2. Open the project in Unity Hub using **Unity 2022.3.62f3**.
3. Open `Assets/Scenes/SampleScene.unity` and enter Play mode.

---

## 👨‍💻 Developer

Developed by [Eren Yusuf Can](https://github.com/erenyusufcan) as a completed Unity game development portfolio project.
