using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Participation                          //Tiene cinco atributos propios y relaciones con una carrera, un contrato, varios eventos y varias penalizaciones
    {
        public int Id { get; set; }

        public int FinalRacePosition { get; set; }

        public DateTime? RaceTime { get; set; }                 // ? permite que RaceTime sea null

        public ResultStatus Status { get; set; }

        public int Points { get; set; }

        [Required]
        public virtual Race Race { get; set; }

        [Required]
        public virtual Contract Contract { get; set; }

        public virtual ICollection<Event> Events { get; set; }

        public virtual ICollection<Penalty> Penalties { get; set; }
    }
}
