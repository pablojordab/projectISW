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

        // Caso 2
        ICollection<Team> GetAllTeams();
        ICollection<Driver> GetDriversWithoutTeamToday();
        void HireDriver(Team team, Driver driver, DriverRole role, DateTime start, DateTime endContract);

        // Caso 3
        ICollection<Race> GetPendingRaces();
        ICollection<Driver> GetRegisteredDrivers(Race race);
        ICollection<Driver> GetAvailableDrivers(Race race);
        void RegisterDriverInRace(Race race, Driver driver);
        void UnregisterDriverFromRace(Race race, Driver driver);

        // Caso 4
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

        // Caso 7
        void PenalizeEvent(Noted evento, Participation participante, PenaltyType tipo, PenaltyApplication aplicacion);
        // Fin del Caso 7

        // Caso 8
        ICollection<Penalty> GetRacePenalties(Race carrera);
        // Fin del Caso 8

    }
}