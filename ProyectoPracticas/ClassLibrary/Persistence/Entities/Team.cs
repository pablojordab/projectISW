using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Team
    {
        public string Headquarter
        {
            get;
            set;
        }

        [Key]
        public string Name
        {
            get;
            set;
        }

        public string TeamPrincipal
        {
            get;
            set;
        }

        public virtual ICollection<Contract> Contracts
        {
            get;
            set;
        }
    }
}