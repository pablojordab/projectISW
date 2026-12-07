using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Race
    {
        // Máximo de pilotos que un mismo equipo puede inscribir en una carrera
        public const int MaxDriversPerTeam = 2;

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

        // La carrera aún no se ha disputado
        public bool IsPending(DateTime today)
        {
            return Date.Date >= today.Date;
        }

        // Participación del piloto en esta carrera, o null si no está inscrito
        public Participation GetParticipationOf(Driver driver)
        {
            return Participations.FirstOrDefault(p => p.Contract.Driver.Code == driver.Code);
        }

        public bool IsDriverRegistered(Driver driver)
        {
            return GetParticipationOf(driver) != null;
        }

        public ICollection<Driver> GetRegisteredDrivers()
        {
            return Participations.Select(p => p.Contract.Driver).ToList();
        }

        // Número de pilotos del equipo inscritos en esta carrera
        public int CountParticipantsOf(Team team)
        {
            return Participations.Count(p => p.Contract.Team.Name == team.Name);
        }



        public override string ToString() 
        { 
            return (Circuit != null ? Circuit.Name : "Carrera") + " (" + Date.ToShortDateString() + ")"; 
        }
    }
}
