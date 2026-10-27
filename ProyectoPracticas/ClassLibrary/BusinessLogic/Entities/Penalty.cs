using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty
    {
        public Penalty()
        {
            this.Application = PenaltyApplication.None;      // Asignamos por defecto Application a None
            this.Type = PenaltyType.NoFurtherAction;         // Asignamos por defecto Type a NoFurtherAction
        }


        // int Id se omite porque se asigna automáticamente con Entity Framework. Aquí incluimos application y type para especificar la sanción
        public Penalty (PenaltyApplication application, PenaltyType type, Noted notedEvent, Participation participation, bool servedDuringRace = false) :this()
        {
            this.Application = application;
            this.ServedDuringRace = servedDuringRace;
            this.Type = type;
            this.NotedEvent = notedEvent;
            this.Participation = participation;
        }
    }
}
