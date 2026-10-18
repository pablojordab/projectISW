using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Circuit
    {
        public Circuit() { 
            Races = new List<Race>();
        }

        public Circuit(String Country, String Name, Double Kms)
        {
            this.Country = Country;
            this.Name = Name;
            this.Kms = Kms;

            Races = new List<Race>();
        }
    }
}
