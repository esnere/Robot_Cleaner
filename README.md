# Robot_Cleaner

A simple C# console program that simulates a vacuum cleaner robot moving on a grid map.  
The robot can use two strategies:
- **S-Pattern Strategy**: moves row by row across the map
- **Random Path Strategy**: moves randomly until all dirt is cleaned

## Features
- Define a grid map with obstacles and dirt
- Switch between different cleaning strategies
- Display the map and cleaning progress in the console

## Project Structure
- `ICleaningStrategy.cs` — strategy interface
- `S_PatternStrategy.cs` — row by row cleaning
- `RandomPathStrategy.cs` — random cleaning
- `Map.cs` — grid with obstacles and dirt
- `Robot.cs` — robot implementation
- `Program.cs` — main entry point

## How to Run
1. Open the project in **Visual Studio** or any C# IDE
2. Build the solution
3. Run the program  
   The console will display the map and cleaning progress

Legend:  
- `.` = clean cell  
- `*` = dirt  
- `#` = obstacle  

## Future Improvements
- Add more cleaning strategies
- Save map configuration to file
- Add battery usage simulation
