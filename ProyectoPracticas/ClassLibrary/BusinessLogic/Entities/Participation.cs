using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Participation
    {
        public Participation()
        {
            this.Status = ResultStatus.None;      // Asignamos por defecto Status a None
            Events = new List<Event>();
            Penalties = new List<Penalty>();
        }

        // int Id se omite porque se asigna automáticamente con Entity Framework.
        public Participation(Contract contract, Race race) : this()
        {
           
            
            this.Contract = contract;
            this.Race = race;
        }



        public override string ToString() 
        { 
            return Contract.Driver.Name; 
        }
    }
}
