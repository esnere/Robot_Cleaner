# Robot Cleaner

A simple C# console application simulating a vacuum cleaner robot navigating and cleaning a grid-based map using different strategies.

## Features

- **Map**: Represents a grid with dirt, obstacles, and cleaned cells.
- **Robot**: Moves around the map, cleans dirt, and avoids obstacles.
- **Cleaning Strategies**:
  - `S_PatternStrategy`: Cleans the map in an S-shaped pattern row by row.
  - `RandomPathStrategy`: Cleans the map by moving to random positions.

## How It Works

1. The map is initialized with a size of 20x10.
2. Dirt and obstacles are placed at specific coordinates.
3. The robot starts with the S-pattern cleaning strategy.
4. After completion, the robot switches to the random path strategy.
5. The map is displayed in the console after each move.

### Legends

- `#` = Obstacle
- `D` = Dirt
- `.` = Empty
- `R` = Robot
- `C` = Cleaned

## Usage

1. Clone the repository.
2. Open the solution in Visual Studio 2022.
3. Build and run the project.

## Requirements

- .NET 10
- C# 14.0
- Visual Studio 2022

