using Hitachi_Solutions_2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hitachi_Solutions_2026.Algorithms
{
    internal interface IFindPath
    {
        string[] SupportedSymbols { get; }

        public (List<Position> Steps, int TotalCost) FindShortestPath(Map map, AstronautId astronautId);

        public Dictionary<AstronautId, (List<Position> Steps, int TotalCost)> FindAllPaths(Map map);

        public bool isForbidden(Map map, Position position);

    }
}
