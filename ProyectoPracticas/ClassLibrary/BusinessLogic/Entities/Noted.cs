using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Noted
    {
        public Noted() : base()
        {
            Investigated = UnderInvestigation.None;
            IncidentType = F1Gest.Entities.IncidentType.None;
        }

        public Noted(string description, int lap, DateTime timeStamp, IncidentType incidentType, Race race, UnderInvestigation investigated = UnderInvestigation.None) : base(description, lap, timeStamp, race)
        {
            IncidentType = incidentType;
            Investigated = UnderInvestigation.None;
        }
    }
}
