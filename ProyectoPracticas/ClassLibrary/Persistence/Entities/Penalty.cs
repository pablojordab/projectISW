using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty                    // Tiene cuatro atributos propios y se relaciona con una participación y un evento de tipo Noted
    {
        public int Id { get; set; }

        public PenaltyApplication Application { get; set; }

        public PenaltyType Type { get; set; }

        public bool ServedDuringRace { get; set; }

        public virtual Participation Participation { get; set; }

        public virtual Noted NotedEvent { get; set; }
    }
}
