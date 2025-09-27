# Unity Soccer Challenge Game

A physics-based soccer game where the player defends their goal against waves of increasingly difficult enemy balls.

## 🎮 Game Features

- **Wave-based gameplay**: Enemies increase in number and speed with each wave
- **Powerup system**: Collect powerups that scale with wave difficulty
- **Turbo boost**: Press spacebar for a speed boost with particle effects
- **Progressive difficulty**: Enemy speed and count increase each wave
- **Physics-based knockback**: Hit enemies to send them flying

## 🎯 Game Mechanics

### Controls
- **Arrow Keys/WASD**: Move the player
- **Spacebar**: Activate turbo boost (2x speed for 0.5 seconds)

### Power Systems
- **Normal Hit**: 10 force knockback
- **Powerup Hit**: 25 force knockback
- **Turbo Hit**: 30 force knockback
- **Turbo + Powerup Combo**: 75 force knockback!

### Wave Progression
- Each wave spawns more enemies (Wave 1 = 1 enemy, Wave 2 = 2 enemies, etc.)
- Enemy speed increases by 2 units per wave
- Powerups scale with waves to maintain balance

## 📁 Scripts

### Core Scripts
- **PlayerControllerX.cs**: Player movement, turbo boost, powerup collection, and enemy collision
- **EnemyX.cs**: Enemy AI that moves toward the player's goal
- **SpawnManagerX.cs**: Wave spawning, difficulty scaling, and powerup management

### Script Features

#### PlayerControllerX
- Turbo boost system with cooldown
- Powerup duration management
- Dynamic knockback force calculation
- Particle effect integration

#### EnemyX
- Automatic player goal targeting
- Configurable movement speed
- Collision detection with goals

#### SpawnManagerX
- Progressive wave difficulty
- Dynamic enemy speed scaling
- Automatic powerup respawning
- Player position reset between waves

## 🚀 Setup Instructions

1. Clone this repository
2. Open the project in Unity (2020.3 or later recommended)
3. Ensure all GameObjects are properly tagged:
   - Player: "Player"
   - Enemies: "Enemy"
   - Powerups: "Powerup"
4. Set GameObject names:
   - Player Goal: "Player Goal"
   - Enemy Goal: "Enemy Goal"
   - Focal Point: "Focal Point"
   - Smoke Particle: "Smoke_Particle"

## 🛠️ Configuration

### Inspector Settings

#### Player Controller
- `Speed`: 500 (default)
- `Power Up Duration`: 5 seconds
- `Turbo Boost Multiplier`: 2x speed
- `Turbo Boost Duration`: 0.5 seconds
- `Turbo Boost Cooldown`: 2 seconds
- `Turbo Impact Multiplier`: 3x knockback

#### Enemy
- `Speed`: 20 (default, auto-scales with waves)

#### Spawn Manager
- `Base Enemy Speed`: 20
- `Speed Increase Per Wave`: 2
- `Max Enemy Speed`: 50
- `Spawn Powerup On Expiry`: true

## 📝 Version History

### v1.0
- Fixed enemy knockback direction
- Fixed wave spawning to count enemies instead of powerups
- Added powerup expiration timer
- Fixed enemy movement initialization
- Added turbo boost feature
- Implemented progressive difficulty
- Added scaling powerup system
- Fixed turbo boost vertical movement bug
- Enhanced turbo knockback mechanics

## 🎨 Assets Required

- Player sphere/ball model
- Enemy sphere/ball models
- Powerup prefab
- Soccer field/arena
- Goal objects
- Particle system for turbo boost

## 🐛 Known Issues

- None currently reported

## 💡 Future Enhancements

- Score tracking system
- High score leaderboard
- Multiple powerup types
- Different enemy types
- Sound effects and music
- Main menu and pause functionality

## 📄 License

This project is for educational purposes.

## 🤝 Contributing

Feel free to fork this project and submit pull requests with improvements!

---

**Made with Unity** | **Challenge 4 - Soccer Scripting**