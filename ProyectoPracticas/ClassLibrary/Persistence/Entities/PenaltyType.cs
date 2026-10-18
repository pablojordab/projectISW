using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public enum PenaltyType : int
    {
        SAndG = 0,
        PitLaneThrough = 1,
        DropPosition = 2,
        FiveSeconds = 3,
        TenSeconds = 4,
        MonetaryFine = 5,
        Disqualification = 6,
        NoFurtherAction = 7
    }
}
