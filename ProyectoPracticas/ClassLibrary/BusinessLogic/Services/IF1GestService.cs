using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1Gest.Entities;


namespace F1Gest.Services
{
    public interface IF1GestService
    {
        // Borrar todos los datos de la BD
        void RemoveAllData();

        // Salvar todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        void Commit();

        // Necesario para la inicialización de la BD
        void DBInitialization();

        //
        // A partir de aquí los necesarios para los CU solicitados
        //
        void SaveDriver(Driver driver);


        ICollection<Race> GetAllRaces();
        ICollection<Participation> GetParticipationsByRace(Race carrera);
        void AddEvent(String descripcion, int vuelta, DateTime fecha, IncidentType tipo, Race carrera, ICollection<Participation> participantes);

        // Caso 5
        ICollection<Noted> GetNotedEventsNotInvestigated(Race carrera);
        void ReviewEvent(Noted evento, bool investigar);
        // Fin del Caso 5

        // Caso 6
        ICollection<Noted> GetInvestigatedEventsWithoutPenalty(Race carrera);
        void NoPenaltyEvent(Noted evento);
        // Fin del Caso 6

    }
}
