# ⚙️ SteamPunk Sorting Game
**A high-fidelity 3D puzzle-sorting experience built with Unity and C#.**

[![Unity Version](https://img.shields.io/badge/Unity-2021.3%20LTS+-blue.svg)](https://unity.com/)
[![Genre](https://img.shields.io/badge/Genre-Puzzle%20/%20Sorting-orange.svg)](#)

**SteamPunk Sorting Game** is a technical showcase of physics-based interaction and stylized industrial aesthetics. Players must identify and sort mechanical components into designated pneumatic bins, managing increasing speed and complexity.

---

## 📸 Media Gallery

### Gameplay Preview
| **Screenshot 1** | **Screenshot 2** | **Screenshot 3** | **Screenshot 4** |
| :---: | :---: | :---:| :---:|
| <img src="./Screenshots/Screenshot1.png" width="450"> | <img src="./Screenshots/Screenshot2.png" width="450"> | <img src="./Screenshots/Screenshot3.png" width="450"> | <img src="./Screenshots/Screenshot4.png" width="450"> |

---

## 🛠 Features & Mechanics

### 1. Physics-Driven Interaction System
Unlike standard UI-based sorting, this project utilizes a custom **Physics Interaction Wrapper**.
* **Drag-and-Drop:** Implemented using `Camera.ScreenPointToRay` mapped to a `ConfigurableJoint` system to give items "weight" and momentum during movement.
* **Collision Filtering:** Used **Unity Physics Layers** to ensure mechanical parts only interact with valid sorting triggers, preventing clipping and erratic physics behavior.

### 2. Event-Driven Feedback (Game Juice)
To maximize "Game Feel," the logic is decoupled from the visuals using **C# Actions**.
* **Decoupling:** When a correct sort occurs, an event is fired. The Score Manager, Particle Manager, and Sound Manager all listen for this event independently, ensuring a bug-resistant and modular architecture.

### 3. Object Pooling for Mechanical Parts
To handle the continuous spawning of cogs, gears, and valves without causing **Garbage Collection (GC)** spikes, I implemented a robust **Object Pooler**.
* **Performance:** This prevents the overhead of `Instantiate` and `Destroy` calls, maintaining a consistent 60+ FPS even during peak gameplay intensity.

---

## 💻 Technical Implementation Detail

### Generic Sortable Item Pattern
Each item in the game inherits from a `BaseSortableItem` class. 
* **The Logic:** Instead of hard-coding item types, the system uses an **ID-based matching system**.
* **Scalability:** New mechanical parts can be added to the game by simply creating a new **ScriptableObject** and assigning it to a prefab. The sorting bins automatically detect if the item's `ID` matches their required `TargetID`.



---

## 🏗 Project Structure
```text
SteamPunk_Sorting_Game/
├── Assets/
│   ├── _Project/
│   │   ├── Scripts/         # Core Logic (Interaction, Pooling, Scoring)
│   │   ├── Prefabs/         # Mechanical components and Bins
│   │   ├── ScriptableObjs/  # Item Data and Level Configurations
│   │   └── Shaders/         # Custom Metallic & Steam Shaders
│   └── Media/               # Screenshots and Demo Videos

## 🧠 What I Learned

🛠 Software Engineering & C#

### 1. Software Engineering & C#
**Singleton vs. Dependency Injection:** Learned when to use singletons for global managers (like ScoreManager) and when to avoid them to keep the code testable.
**Coroutines for Gameplay Loops:** Utilized Coroutines to manage timed level sequences and pneumatic door animations without blocking the main thread. 

### 2. The Multi-Step Frying Logic (State Machine)
**Challenge:** Handling the transition of a steak from `Raw` → `Cooked` → `Burned` while managing UI updates and sound effects simultaneously.
**Solution:** I developed a state-driven logic within the `StoveCounter`. By using a timer-based check against a **ScriptableObject** data set, the counter independently manages its own state. 
* This decoupled the logic: the Stove only cares about the timer, while the **Sound Manager** and **UI** simply listen for state change events to trigger the "sizzling" audio or the "warning" flashing effect.

---

## 🎓 What I Learned

### 🛠 Software Engineering & C#
**Singleton vs. Dependency Injection:** Learned when to use singletons for global managers (like ScoreManager) and when to avoid them to keep the code testable.
**Coroutines for Gameplay Loops:** Utilized Coroutines to manage timed level sequences and pneumatic door animations without blocking the main thread.

### 🎨 Technical Art & UX
* **Visual Polish:** Implemented Post-Processing stacks (Bloom, Vignette, and ACES Color Grading) to achieve the Victorian-Industrial "gritty" look.
* **Haptic Feedback:** The importance of using particle bursts and sound pitch-shifting to provide immediate positive reinforcement to the player.

### 🚀 Optimization
* **Batching:** Reduced Draw Calls by using Static Batching for the industrial environment and ensuring mechanical parts share a common material palette.

### 📈 Project Management
* **Modularization:** Learned how to structure a Unity project so that art assets, UI, and core logic are isolated, allowing for parallel development.
