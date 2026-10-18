using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class F1Championship
    {
        public F1Championship()
        {
            Races = new List<Race>();
        }

        public F1Championship(string regulation, int year) : this()     // : this() llama al constructor vacío: también crea la lista cuando utilizas el constructor con parámetros
        {
            Regulation = regulation;
            Year = year;
        }
    }
}
