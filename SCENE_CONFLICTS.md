# The Golden Rule: Avoiding Scene Conflicts

## The Problem
Unity Scene files (`.unity`) do not merge well.
**Scenario:**
- **You** move a platform in `Level1.unity`.
- **Your Teammate** changes the lighting in `Level1.unity`.
- **Result:** Git produces a "Merge Conflict". Fixing this manually is nearly impossible because the file is unreadable machine code (YAML). You will likely have to throw away one person's work.

---

## Solution 1: The Prefab Pattern (RECOMMENDED)
**Rule:** Never build logic directly in the Scene. Use Prefabs.

1. **Create a Prefab:**
   - Create your Player, Enemy, or UI in the Hierarchy.
   - Drag it into the `Assets/Prefabs` folder.
   - **Delete** it from the scene and drag the **Prefab** back in (so it's blue).
2. **Edit the Prefab, NOT the Scene:**
   - Double-click the Prefab in the Project view to open "Prefab Mode".
   - Make your changes here and save.
   - **Why?** Prefabs are separate files (`.prefab`). Two people can edit two different prefabs at the same time without touching the Scene file.

## Solution 2: Scene Splitting (Additive Loading)
Split your level into multiple scenes that load together.
1. **Level_Art.unity:** Static meshes, terrain, lights. (Artist works here)
2. **Level_Gameplay.unity:** Player spawn points, scripts, triggers, colliders. (Programmer works here)
3. **Level_UI.unity:** Canvas, HUD, Menus.

**How to use:**
- Open `Level_Gameplay`.
- Drag `Level_Art` from the project folder into the Hierarchy window.
- Right-click `Level_Art` in Hierarchy -> "Load Scene Additive".

## Solution 3: The "Conch Shell" (Communication)
If you MUST work on the scene file itself (e.g., placing enemies):
1. Message your teammate: *"I am locking the Scene."*
2. Teammate agrees not to touch it.
3. Do your work, push, and tell them: *"Scene unlocked, pull now."*
