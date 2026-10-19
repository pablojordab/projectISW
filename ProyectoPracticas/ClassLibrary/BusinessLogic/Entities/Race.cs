using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Race
    {
        public Race()
        {
            // Colecciones
            Participations = new List<Participation>();
            Events = new List<Event>();
        }

        // Propios en orden alfabetico (date, laps), luego asociaciones a 1 (championship, circuit).
        // No se incluye Id: lo asigna EF.
        public Race(DateTime date, int laps, F1Championship championship, Circuit circuit) : this()
        {
            this.Date = date;
            this.Laps = laps;

            // Relaciones a 1
            Championship = championship;
            Circuit = circuit;
        }
    }
}
