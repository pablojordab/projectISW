using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Gest.Entities
{
    public partial class F1Championship
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None),Key()]
        public int Year { get; set; }

        public string Regulation { get; set; }

        public virtual ICollection<Race> Races { get; set; }
    }
}
