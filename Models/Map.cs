using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hitachi_Solutions_2026.Models
{
    internal class Map
    {
        public const int MinMapSize = 2;
        public const int MaxMapSize = 100;

        public string[][] Matrix { get; set; }
        public Position StationPosition { get; set; }
        public Dictionary<AstronautId, Astronaut> Astronauts { get; private set; }

        public int RowsCount => Matrix.Length;
        public int ColumnsCount => Matrix[0].Length;

        public Map(int rows, int columns)
        {
            Matrix = new string[rows][];
            for (int i = 0; i < rows; i++)
            {
                Matrix[i] = new string[columns];
            }
            Astronauts = new Dictionary<AstronautId, Astronaut>();
        }
        public static bool IsValidPosition(Map map, Position position)
        {
            return position.Row >= 0 && position.Row < map.RowsCount &&
                               position.Column >= 0 && position.Column < map.ColumnsCount;
        }
    }
}
