using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Driver
    {
        public Driver()
        {
            Contracts = new List<Contract>();
        }

        public Driver(string code, string name, string nationality, int number) : this()
        {
            this.Code = code;
            this.Name = name;
            this.Nationality = nationality;
            this.Number = number;
        }

        // Contrato en vigor en esa fecha, o null si no tiene
        public Contract GetContractOn(DateTime date)
        {
            return Contracts.FirstOrDefault(c => c.IsActiveOn(date));
        }

        // El piloto tiene equipo en esa fecha
        public bool HasTeamOn(DateTime date)
        {
            return GetContractOn(date) != null;
        }
    }
}
