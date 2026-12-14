# Unity Slot Machine Game

A basic slot machine game built in Unity with smooth reel animations, randomized outcomes, and winning logic.

## 📋 Game Overview

The Slot Machine game features:
- **3 reels** with various symbols (Cherry, Lemon, Orange, Plum, Bell, Star, Wild)
- **Winning logic**: Player wins when all 3 reels show the same symbol
- **RNG-based outcomes**: Provides fair and unpredictable results
- **Payout system**: Different symbols have different payout multipliers
- **Balance management**: Players start with $1000 balance, can bet and win

## 🎮 How to Play

1. **Start the Game**: Open the Unity project and load the 'SlotCanvas' scene
2. **Place Your Bet**: Use the betting panel to set your bet amount (minimum $10)
3. **Spin**: Click the **Spin** button to set the reels in motion
4. **Watch Results**: Reels spin and stop randomly - if all three show the same symbol, you win!
5. **Collect Winnings**: Automatic balance updates - keep playing or cash out

### Symbol Payouts
| Symbol | Multiplier |
|--------|------------|
| Cherry | 5x         |
| Lemon  | 3x         |
| Orange | 4x         |
| Plum   | 6x         |
| Bell   | 10x        |
| Star   | 20x        |
| Wild   | 50x        |

## 📁 Project Structure

```
UnitySlotGame/
├── Assets/
│   ├── Animations/         - Reel animation controllers
│   ├── Prefabs/            - Reel and symbol prefabs
│   ├── Scripts/            - C# game logic
│   │   ├── SlotMachine.cs    - Main game controller
│   │   ├── SymbolFactory.cs  - Symbol creation and pooling
│   │   ├── UIManager.cs      - UI updates and messages
│   │   ├── SlotReel.cs       - Single reel control
│   │   ├── Symbol.cs         - Symbol data class
│   │   └── SymbolType.cs     - Symbol type enum
│   ├── UI/                 - Canvas and UI elements
│   └── Sounds/             - (Optional) Audio assets
├── Build/                  - WebGL build output
│   └── WebGL/              - WebGL build folder
├── ProjectSettings/        - Unity project configuration
└── README.md               - This file
```

## 🛠️ Technical Implementation

### Core Scripts
- **SlotMachine.cs**: Orchestrates the entire game - handles betting, spinning, win detection, and payouts
- **SymbolFactory.cs**: Manages symbol pooling and creation for efficient instantiation
- **UIManager.cs**: Handles all UI updates including balance, bet amounts, and win/loss messages
- **SlotReel.cs**: Controls individual reel spinning animation and symbol swapping
- **Symbol.cs**: Data class representing a single slot symbol
- **GameManager.cs**: Singleton manager that persists across scenes and ties systems together

### Key Features
- **Smooth Animations**: Reels spin with acceleration and deceleration for realistic feel
- **RNG System**: Uses System.Random for unpredictable, fair outcomes
- **Win Detection**: Checks all three reels for matching symbols after each spin
- **Payout System**: Configurable multipliers for each symbol type
- **Balance Management**: Starts at $1000, bets deducted, winnings added

### Animation System
- Animator Controller with states for IDLE and SPIN
- Sequential reel spinning with 0.3s delays between each reel
- Easing function for smooth landing on final symbols

## 🚀 Building for WebGL

To build the WebGL version:

1. Open the Unity Project
2. Go to **File > Build Settings**
3. Select **WebGL** as the platform
4. Add the current scene to the build list
5. Click **Build** and choose the `/Build/WebGL` directory

The WebGL build will be located at `Build/WebGL/` after completion.

## 💡 Approach & Design Decisions

- **Object-Oriented Design**: Each component has a single responsibility (Reel, Symbol, Factory, UI)
- **Singleton Pattern**: GameManager provides global access to systems without tight coupling
- **Component-Based**: Unity's component system used extensively for flexible configuration
- **Symbol Pooling**: Efficient memory management by reusing symbol instances
- **Sequential Spinning**: Reels spin one after another for visual clarity and anticipation

## 🎨 Bonus Features (Optional)

The current implementation includes:
- **Wild Symbol**: Highest payout (50x), substitutes for other symbols
- **Progressive Bet Levels**: Adjustable bet amounts within balance limits
- **Balance Reset**: One-click reset to initial $1000 balance

## 📝 Notes

- This project was created as a test assignment and uses placeholder symbol graphics
- Actual sprite assets would need to be imported for visual production
- Animation clips are configured in the Animator Controller; actual animation data would be created in the Unity Editor
- The WebGL build requires Unity 2021.3 or later to generate