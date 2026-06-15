# SPACE 2026 - Cosmic Navigation

A C# .NET console application that guides up to three astronauts through an asteroid field to reach a Space Station using the shortest possible path.

## How it works

The user provides a grid-based cosmic map containing astronauts (`S1`, `S2`, `S3`), open space (`O` or `0`), asteroids (`X`), and a Space Station (`F`). The program runs BFS from the station, finds the shortest path for each astronaut, and displays the results sorted by distance (shortest first). Unreachable astronauts are reported as failed missions.



## Design patterns

- **Strategy** - `IFindPath` defines the pathfinding contract. `FindPathBasic` implements it with BFS. 

- **Memoization** - `FindAllPaths` runs a single BFS from the station and caches the result. Subsequent calls with the same map return instantly, avoiding redundant traversals when querying individual astronauts.

- **Lazy Initialization** - The BFS computation is deferred until the first call to `FindAllPaths`.

## Example

```
Map rows: 5
Map columns: 7
Cosmic map:
S1 0 X 0 0 0 S2
X 0 0 0 0 X 0
X X 0 X 0 X 0
0 X X 0 0 X 0
0 X X 0 0 0 F

--- NAVIGATION RESULTS ---
Astronaut S2 - Shortest path: 4 steps
S1 0 X 0 0 0 S2
X 0 0 0 0 X *
X X 0 X 0 X *
0 X X 0 0 X *
0 X X 0 0 0 F

Astronaut S1 - Shortest path: 10 steps
S1 * X 0 0 0 S2
X * * * * X 0
X X 0 X * X 0
0 X X 0 * X 0
0 X X 0 * * F
```