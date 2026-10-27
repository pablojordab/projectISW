using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Contract
    {
        public Contract()
        {
            Participations = new List<Participation>();
        }
        public Contract(Driver driver,DateTime endContract, DriverRole role, Team team, DateTime start)
        {
            this.EndContract = endContract;
            this.Role = role; 
            this.Start = start;

            Driver = driver;
            Team = team;

            Participations = new List<Participation>();
        }
    }
}
