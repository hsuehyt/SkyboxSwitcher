# Skybox Switcher for Unity Timeline

A lightweight Unity component that lets you switch between different skyboxes using **Timeline Activation Tracks**.  
Ideal for cutscenes, environment transitions, or XR experiences.

---

## Features
- 🔄 Switch skyboxes at precise Timeline moments.
- 🛠 Works with Unity **Activation Tracks** (no custom Playables needed).
- 💡 Optionally restore the original skybox on disable.
- 🌐 Updates ambient lighting and reflections automatically.

---

## Installation
1. Copy `SkyboxSwitcher.cs` into your Unity project (e.g. `Assets/Scripts/`).
2. Create one or more **Materials** using Unity’s skybox shaders (Cubemap, Procedural, etc.).
3. Create empty **GameObjects** and add the **SkyboxSwitcher** component.
4. Assign a different skybox material to each GameObject.

---

## Usage with Timeline
1. Open your **Timeline**.
2. Add an **Activation Track**.
3. Drag in a Skybox Switcher GameObject.
4. Insert **Activation Clips** at the times you want the skybox to change.

Example:  
- `Sky_Morning_Switcher` → active at 0:00  
- `Sky_Noon_Switcher` → active at 0:30  
- `Sky_Night_Switcher` → active at 1:00  

---

## Notes
- Tested with Unity 2020.3+ and Unity 6.x (URP).  
- Works best with a global reflection probe set to *Realtime* or *On Awake*.  
- Timeline looping is supported; skybox changes fire on each loop.  

---

## License
MIT License – feel free to use, modify, and share.