using Hitachi_Solutions_2026.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hitachi_Solutions_2026.Algorithms
{
    internal class FindPathBasic : IFindPath
    {
        public string[] SupportedSymbols => new[] { "X", "0", "O", "F", "S1", "S2", "S3" };
        private static readonly int[] RowDirection = { -1, 1, 0, 0 };
        private static readonly int[] ColumnDirection = { 0, 0, -1, 1 };

        private Dictionary<AstronautId, (List<Position> Steps, int TotalCost)> cachedResults;
        private Map cachedMap;

        public Dictionary<AstronautId, (List<Position> Steps, int TotalCost)> FindAllPaths(Map map)
        {
            if (cachedResults != null && cachedMap == map)
            {
                return cachedResults;
            }

            Dictionary<AstronautId, (List<Position> Steps, int TotalCost)> results = new Dictionary<AstronautId, (List<Position> Steps, int TotalCost)>();
            HashSet<AstronautId> remaining = new HashSet<AstronautId>(map.Astronauts.Keys);

            Queue<Position> queue = new Queue<Position>();
            Position stationPosition = map.StationPosition;

            HashSet<Position> visited = new HashSet<Position>();
            Dictionary<Position, Position> parentMap = new Dictionary<Position, Position>();

            queue.Enqueue(stationPosition);
            visited.Add(stationPosition);
            
            while (queue.Count > 0 && remaining.Count > 0)
            {            

                Position position = queue.Dequeue();

                foreach (var astronautId in remaining.ToList())
                {
                    Position astronautPosition = map.Astronauts[astronautId].Position;
                    if (position.Row == astronautPosition.Row && position.Column == astronautPosition.Column)
                    {
                        List<Position> steps = ReconstructPath(parentMap, position);
                        results[astronautId] = (steps, steps.Count);
                        remaining.Remove(astronautId);
                    }
                }
                

                for (int i = 0; i < RowDirection.Length; i++)
                {
                    Position newPosition = new Position(position.Row + RowDirection[i], position.Column + ColumnDirection[i]);

                    if (!isForbidden(map, newPosition) && !visited.Contains(newPosition))
                    {
                        visited.Add(newPosition);
                        parentMap[newPosition] = position;
                        queue.Enqueue(newPosition);
                    }
                }
            }
            foreach (var astronautId in remaining)
            {
                results[astronautId] = (new List<Position>(), 0);
            }
            cachedResults = results;
            cachedMap = map;

            return results;
        }

        public (List<Position> Steps, int TotalCost) FindShortestPath(Map map, AstronautId astronautId)
        {
            var allPaths = FindAllPaths(map);
            return allPaths[astronautId];
        }

        public bool isForbidden(Map map, Position position)
        {
            return !Map.IsValidPosition(map, position) || map.Matrix[position.Row][position.Column] == "X";
        }

        private List<Position> ReconstructPath(Dictionary<Position, Position> parentMap, Position position)
        {
            List<Position> path = new List<Position>();

            while (parentMap.ContainsKey(position))
            {
                path.Add(position);
                position = parentMap[position];
            }
            return path;
        }
    }
}
