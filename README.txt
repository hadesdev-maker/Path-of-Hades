                                  Path of hades                                                         

This project is a submission for the Unity Programming Test at Black March Studios by Abdul Hadhi Ubaythullah.

---

## Overview

This Unity project demonstrates a grid-based system with pathfinding and enemy AI developed over four assignments:

### Assignment 1 – Grid Block Generation
- Generated a 10x10 grid of Unity cubes as individual GameObjects.
- Each cube has an attached script (`CubeInfo`) storing tile information (position, type, etc.).
- Implemented mouse raycasting to detect which tile is hovered.
- Displays the hovered tile’s grid position in the UI.

### Assignment 2 – Obstacles
- Created a custom Unity Editor tool with 10x10 toggle buttons representing grid tiles.
- Toggled buttons mark tiles as obstacles.
- Obstacle data is saved in a ScriptableObject (`ObstacleData`).
- An `ObstacleManager` reads the ScriptableObject and generates red spheres on obstacle tiles.

### Assignment 3 – Pathfinding
- Added a player unit that can move on the grid.
- Movement is restricted to walkable (non-obstacle) tiles.
- Implemented a custom grid-based pathfinding algorithm (BFS).
- Shows smooth player movement between tiles.
- Input is disabled during player movement to prevent conflicts.

### Assignment 4 – Enemy AI
- Added an enemy unit implementing an AI interface.
- Enemy uses the same pathfinding to move closer to the player.
- Enemy tries to move to one of the 4 adjacent tiles around the player.
- Enemy stays still once it reaches the target tile until the player moves.
- Turn-based system: player and enemy take turns moving.
- Proper OOP concepts applied including interfaces and inheritance.

---

## How to Use

1. Open this project in **Unity 2022.3.20f1**.
2. Open the main scene (Path of hades).
3. Press Play.
4. Hover mouse over the grid to see tile position info on the UI.
5. Click on a valid grid tile to move the player.
6. After the player moves, the enemy takes its turn automatically.
7. Obstacles can be edited via the custom editor tool (in the Unity Editor).

---

## Project Structure Highlights

- **GridManager:** Handles grid generation and tile coordinate conversion.
- **CubeInfo:** Stores info about each tile.
- **ObstacleData:** ScriptableObject storing obstacle info.
- **ObstacleEditor:** Custom editor for toggling obstacles.
- **UnitController:** Base class for units with movement logic.
- **PlayerUnit:** Handles player-specific behavior.
- **EnemyAI / Bats:** Enemy unit implementing AI interface and logic.
- **Pathfinding:** Static class implementing BFS for pathfinding.
- **TurnManager:** Controls turn switching between player and enemy.
- **UI:** Displays hovered tile info and other game info.

---

## Contact

**Abdul Hadhi Ubaythullah (Hades)**  
Email: abdulhadhi.dev@gmail.com  
Portfolio: [https://abdulhadhi.netlify.app](https://abdulhadhi.netlify.app)

---

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
