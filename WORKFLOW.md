# Sabotoori Collaboration Workflow

## 1. Getting Started
**Person A (Owner):**
1. Create an empty repository on GitHub.
2. Run these commands in the project folder:
   ```bash
   git remote add origin <URL>
   git branch -M main
   git push -u origin main
   ```

**Person B (Teammate):**
1. Accept the GitHub invitation.
2. Clone the repository:
   ```bash
   git clone <URL>
   ```

## 2. Daily Workflow (The "Feature Branch" Method)
To avoid conflicts (especially with Unity scenes), never work directly on `main`.

### Starting a New Task
1. **Get latest changes:**
   ```bash
   git checkout main
   git pull origin main
   ```
2. **Create a branch:**
   ```bash
   git checkout -b feature/my-new-feature
   ```
   *(Example names: `feature/player-movement`, `art/level-1-design`)*

### Saving Your Work
1. **Stage & Commit:**
   ```bash
   git add .
   git commit -m "Added jump mechanics"
   ```

### Sharing Your Work
1. **Push to GitHub:**
   ```bash
   git push -u origin feature/my-new-feature
   ```
2. **Create a Pull Request (PR):**
   - Go to GitHub, click "Compare & pull request".
   - Review the changes.
   - Click "Merge pull request".

## 3. Critical Rules for Unity
1. **Scene Files:** NEVER work on the same `.unity` (Scene) file at the same time. This causes conflicts that are very hard to fix.
   - *Tip:* Use Prefabs for gameplay logic so you can edit objects without opening the Scene file.
   - *Tip:* Split levels into multiple scenes (e.g., "Level_Geometry", "Level_Lighting", "Level_Gameplay") using Additive Loading if you must work on the same level.
2. **Meta Files:** Always commit `.meta` files. They link your assets to Unity. If you see a "missing script" or "broken reference" error, it's often because a meta file wasn't committed.
3. **Closing Unity:** It is safest to close the Unity Editor (or at least save the project) before switching branches in Git. Unity locks files while open.

## 4. Fixing Conflicts
If you both edit the same script:
1. Git will warn you about a conflict.
2. Open the file in VS Code.
3. Look for `<<<<<<< HEAD` and `>>>>>>> feature/...`.
4. Choose which code to keep, delete the markers, and save.
5. Commit the resolved file.
