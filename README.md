# Farm Fighters

**Farm Fighters** is a hybrid farming simulation, tower defense, and action RPG developed in Unity 6. Explore a world where agricultural management meets tactical combat. Cultivate genetically modified crops by day and defend your farmhouse from relentless monster waves by night.

---

## 🎮 Gameplay Overview

The game operates on a strict **Day/Night Cycle**:

*   **☀️ Daytime: Expand & Experiment**
    Manage your farm using a variety of specialized tools. Use the DNA Workshop to splice unique traits onto your seeds, creating powerful organic turrets. Manage your limited Energy pool to till, plant, and water your crops before the sun sets.
*   **🌙 Nighttime: Defend your Harvest**
    As darkness falls, monsters emerge from the treelines to destroy your crops and farmhouse. Your matured plants will automatically engage enemies with unique projectiles, while you can jump into the fray with melee attacks to push back the horde.

---

## 🧬 Modular Genetics System

The core of Farm Fighters is the **DNA Workshop**. By collecting DNA from fallen foes, you can splice up to 2 unique traits onto any seed.

### Available Traits (13 Total)
*   🔴 **Offensive (Red DNA):**
    *   **Fire**: Burn enemies for damage over time.
    *   **Poison**: Slow and weaken enemies with toxins.
    *   **Attack Speed**: Increase fire rate significantly.
    *   **Piercing**: Projectiles pass through multiple enemies.
    *   **Multi-Shot**: Attack the two nearest enemies simultaneously.
*   🔵 **Defensive (Blue DNA):**
    *   **Armor**: Increase the plant's maximum health.
    *   **Thorns**: Reflect a portion of damage back at attackers.
    *   **Regen**: Slowly heal missing HP over time.
    *   **Shield**: Generate a protective barrier that absorbs hits.
*   🟢 **Utility (Green DNA):**
    *   **Fast-Grow**: Dramatically reduce time needed to reach maturity.
    *   **Multi-Harvest**: Harvest a plant multiple times before it expires.
    *   **Gold Generator**: Periodically produce gold while healthy.
    *   **Spread**: Small chance to automatically plant a clone in adjacent soil.

---

## ⌨️ Controls

| Input | Action |
| :--- | :--- |
| **W, A, S, D** | Move Player |
| **SHIFT (Hold)** | Sprint (Consumes Energy) |
| **SPACEBAR** | Melee Attack (Consumes Energy) |
| **ESC** | Toggle Pause Menu |
| **Mouse Hover** | Inspect Crops, Marketplace Prices, DNA Categories |
| **Left Click** | Use Active Tool / Interact with UI |
| **1 - 6** | Select Hotbar Tools |

### 🛠️ Toolset
1.  **Shovel**: Dig up plants or reset tilled soil.
2.  **Hoe**: Till raw dirt into farmable soil.
3.  **Bucket**: Water thirsty plants (Refill at the Farm House or Well).
4.  **Seeds**: Plant selected seeds. **Tap '4' multiple times** to cycle through your seed inventory.
5.  **Move**: Click a plant to pick it up, then click an empty soil tile to relocate it.
6.  **Sickle**: Clear weeds and debris from the field.

---

## 🚀 Key Features

*   **Absolute Scene Persistence**: Every tile, crop (including growth stage, health, and traits), and monster state is serialized and saved across all scene transitions.
*   **Dynamic Wave Scaling**: Enemy health, damage, and speed scale based on the current Day and Wave Number, ensuring a balanced challenge that starts accessible on Day 1.
*   **Streamlined UI**: A high-contrast HUD and a unified "Dock" style hotbar provide clear visibility for Gold, DNA, Energy, and Time.
*   **Tactical AI**: Monsters use pathfinding to prioritize targets, while plants utilize proximity-based logic and custom projectile colors for varied combat feedback.

---

## 🛠️ Technical Details

*   **Engine**: Unity 6.4 (Darwin)
*   **Input**: New Unity Input System (Direct Polling)
*   **Rendering**: Universal Render Pipeline (URP) with 2D Sprite-focused shaders.
*   **UI System**: TextMeshPro with programmatic high-contrast outlines and dynamic layout management.
