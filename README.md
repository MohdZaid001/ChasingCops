# 🚔 ChasingCops

Endless police chasing game developed using Unity and C#. Escape chasing police vehicles, collect rewards, unlock cars, and compete on an online leaderboard.

The project explores procedural generation, enemy AI, vehicle mechanics, player progression, mobile game development, and third-party service integration.

![Unity](https://img.shields.io/badge/Unity-6-000000?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Android](https://img.shields.io/badge/Android-3DDC84?style=for-the-badge&logo=android&logoColor=white)


## ✨ Features

- Endless police pursuit gameplay
- Procedurally generated world
- Multiple playable vehicles
- Enemy AI and dynamic enemy spawning
- Mobile joystick controls
- Coins and diamond collection
- Vehicle shop and unlocking system
- Weapon, shield, and magnet power-ups
- Power-up upgrade system
- Daily rewards
- Reward spin wheel
- Online leaderboard
- Second-chance revival system
- Rewarded and interstitial advertisements
- Persistent player progress
- Sound and music controls

## 📸 Screenshots

<div align="center">
  <img src="docs/screenshots/ss.jpeg" width="100%" alt="Screenshots"/>
</div>

## 🎥 Gameplay Demo

[![Watch Gameplay](https://i.ytimg.com/an_webp/Lb-GT0_eAOg/mqdefault_6s.webp?du=3000&sqp=CIjK29gG&rs=AOn4CLA0ukJAVts_mVZVXB6lJgvU3R3yaQ)](https://www.youtube.com/watch?v=Lb-GT0_eAOg)

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| Unity Engine | Game development and rendering |
| C# | Gameplay logic and systems |
| Procedural Generation | Dynamic environment generation |
| Unity Coroutines | Custom UI animations and transitions |
| Unity LevelPlay | Advertisement mediation |
| Unity Ads | Advertisement network |
| Unity Leaderboards | Online leaderboard integration |
| Unity Authentication | Player authentication |

## ⚙️ Technical Implementation

### Procedural World Generation

The game dynamically generates environment chunks based on player movement, creating an endless playable world without requiring a predefined full map.

### Enemy AI

Enemy vehicles dynamically spawn and pursue the player throughout gameplay. Different enemy types provide increasing challenges during a pursuit.

### Player Progression

Players collect coins and diamonds that can be used to unlock vehicles, purchase upgrades, and access additional gameplay features.

### Power-up System

The game includes multiple power-ups:

- **Weapon:** Helps eliminate pursuing enemies.
- **Shield:** Provides temporary protection.
- **Magnet:** Attracts nearby collectible coins.

Power-ups can be upgraded using in-game currency.

### Online Leaderboard

Unity Leaderboards, part of Unity Gaming Services (UGS), is integrated to submit player high scores and display online rankings. Unity Authentication is used to authenticate players and associate scores with their player profiles.

### Advertisement Integration

Unity LevelPlay is used to manage rewarded and interstitial advertisements through the Unity Ads network.

Rewarded advertisements provide optional benefits such as additional spins, revival opportunities, diamonds, and bonus coins.

Interstitial advertisements are displayed at controlled intervals between gameplay sessions. A 24-hour ad-free system allows players to temporarily disable interstitial advertisements while retaining access to optional rewarded advertisements.

## 📂 Project Structure

```text
ChasingCops/
├── Assets/
│   ├── Scripts/
│   ├── Scenes/
│   ├── Prefabs/
│   ├── Plugins/
│   └── Game Assets/
├── Packages/
├── ProjectSettings/
├── docs/
│   └── screenshots/
├── .gitignore
├── .gitattributes
└── README.md
```

## 🚀 Getting Started

### Prerequisites

- Unity Hub
- Unity 6
- Android Build Support
- Git
- Git LFS

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/MohdZaid001/ChasingCops.git
   cd ChasingCops
   git lfs pull
   ```

2. Open the project using Unity Hub.

3. Open the main scene:

   ```text
   Assets/Scenes/Game.unity
   ```

4. Enter Play Mode.

## 👨‍💻 Developer

**Mohd Zaid**

[![GitHub](https://img.shields.io/badge/GitHub-MohdZaid001-181717?style=for-the-badge&logo=github)](https://github.com/MohdZaid001)
---

If you find this project interesting, consider giving it a ⭐.
