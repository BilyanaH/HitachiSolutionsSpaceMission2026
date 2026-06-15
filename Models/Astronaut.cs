using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hitachi_Solutions_2026.Models
{
    internal class Astronaut
    {
        public AstronautId Id { get; }
        public Position Position { get; set; }
        public Astronaut(AstronautId id, int mapRow, int mapColumn)
        {
            this.Id = id;
            this.Position = new Position(mapRow, mapColumn);

        }
    }
}
