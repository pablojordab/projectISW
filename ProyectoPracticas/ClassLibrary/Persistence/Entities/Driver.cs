using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Driver
    {
        public String Name { get; set; }
        [Key]
        public String Code { get; set; }

        public String Nationality { get; set; }

        public int Number {  get; set;  }

        public virtual ICollection<Contract> Contracts { get; set; }
    }
}
