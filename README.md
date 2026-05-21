# Beat Tap - Rhythm Game

## 🎮 Game Overview
Beat Tap is a simple rhythm-based game developed using Unity 2D 

The player must press the **Spacebar** in sync with falling notes and background music to score points and maintain combos.

---

# ✨ Features

- 🎵 Background rhythm music
- ⏱ Timing-based input system
- 🎯 Falling note mechanics
- ✅ Hit / Miss detection
- 📈 Score and combo system
- 🔁 Restart button
- 🎨 Simple neon-themed UI

---

# 🛠 Engine Used

- Unity 2D
- C#

---

# 🎮 Controls

| Key | Action |
|---|---|
| Spacebar | Hit note |
| Restart Button | Restart game |

---

# ⚙️ How Timing Was Handled

The game uses:
- A note spawning system with fixed intervals
- Collision overlap detection inside the hit zone
- Keyboard input synchronization using the Spacebar

When the player presses Space:
- If a note is inside the hit zone → Hit registered
- Otherwise → Miss registered

---

# 📂 Scripts Used

| Script | Purpose |
|---|---|
| GameManager.cs | Handles score, combo, and UI |
| NoteMovement.cs | Moves notes downward |
| NoteSpawner.cs | Spawns notes repeatedly |
| PlayerInput.cs | Detects player timing input |
| RestartGame.cs | Restarts the game |

---

# 🎨 Theme & Design

| Element | Color |
|---|---|
| Background | Dark Gray (#121212) |
| Notes | Pink (#FF4081) |
| Hit Line | Cyan (#00E5FF) |
| Combo Text | Yellow (#FFD600) |

The game follows a neon arcade visual style.

---

# 📸 Screenshots
<img width="1920" height="1080" alt="Screenshot (464)" src="https://github.com/user-attachments/assets/91e1c1b5-e980-4439-a46c-5fa25dc5fc8f" />
<img width="1920" height="1080" alt="Screenshot (463)" src="https://github.com/user-attachments/assets/44174cb3-ced0-4f4b-8da7-e49d2e012c9d" />
<img width="1920" height="1080" alt="Screenshot (462)" src="https://github.com/user-attachments/assets/9ee9e487-43bf-41af-83c9-6fa881a6f7ed" />

---

# 📚 What I Learned

- Rhythm game mechanics
- Audio integration in Unity
- Timing and synchronization systems
- UI score handling
- Object spawning systems
- Hit detection using colliders

---

# ⚠️ Challenges Faced

- Synchronizing notes with music
- Balancing note speed and spawn interval
- Implementing accurate hit detection
- Managing combo and score systems

---

# 🚀 Future Improvements

- Multiple note lanes
- Different difficulty levels
- Better visual effects
- Perfect / Good / Bad scoring
- Main menu and pause system

---

# ▶️ How to Run

1. Open the project in Unity
2. Open `MainScene`
3. Press Play in Unity Editor

OR

Run the built executable from the Build folder.
