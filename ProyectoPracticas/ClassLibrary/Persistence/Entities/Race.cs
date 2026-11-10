using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Race
    {

        public int Id { 
            get; 
            set; 
        }

        public int Laps {
            get;
            set;
        }

        public DateTime Date {
            get;
            set;
        }
        [Required]
        public virtual F1Championship Championship { get; set; }                // Cardinalidad máxima 1
        public virtual ICollection<Participation> Participations { get; set; }  // Cardinalidad máxima *
        public virtual ICollection<Event> Events { get; set; }
        [Required]// Cardinalidad máxima *
        public virtual Circuit Circuit { get; set; }                            // Cardinalidad máxima 1
    }
}
