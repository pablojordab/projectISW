using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

using F1Gest.Entities;
using F1Gest.Persistence;


namespace F1Gest.Services
{
    public class F1GestService: IF1GestService
    {
        private readonly IDAL dal;

        public F1GestService(IDAL dal)
        {
            this.dal = dal;
        }

        /// <summary>
        /// Borra todos los datos de la BD
        /// </summary>
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        /// <summary>
        /// Salva todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        /// </summary>
        public void Commit()
        {
            dal.Commit();
        }

        /// <summary>
        /// Inicializa los datos para que haya ciertos datos para poder usarlos luego
        /// </summary>
        public void DBInitialization()
        {
            RemoveAllData();

            // Dar de alta ciertos datos relevantes para el sistema

            F1Championship f12026 = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            SaveF1Championship(f12026);

            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            SaveCircuit(cAlbert);
            Circuit cShanghai = new Circuit("China", 5.451, "Shanghai");
            SaveCircuit(cShanghai);
            Circuit cCatalunya = new Circuit("España", 4.627, "Catalunya");
            SaveCircuit(cCatalunya);
            Circuit cLasVegas = new Circuit("EE.UU.", 3.650, "Las Vegas");
            SaveCircuit(cLasVegas);
            Circuit cLosail = new Circuit("Catar", 5.380, "Losail");
            SaveCircuit(cLosail);
            Circuit cYas = new Circuit("Abu Dabi", 5.554, "Yas Marina");
            SaveCircuit(cYas);

            Race rAlbert = new Race(new DateTime(2026, 3, 8), 58, f12026, cAlbert); //2601
            SaveRace(rAlbert);
            Race rShanghai = new Race(new DateTime(2026, 3, 15), 56, f12026, cShanghai); //2602
            SaveRace(rShanghai);
			//
			// PARA LAS PRUEBAS CON LOS ALUMNOS HABRÁ QUE DEFINIR UNA CARRERA POSTERIOR A LA FECHA DE ENTREGA
			// SI QUIERO QUE SEA ESTA TOCARÁ PONER LA FECHA DE 23/12/26 PAR ALA ENTREGA FINAL
			// Y 31/01/27 PERO HABRÁ QUE PROBAR LOS CONTRATOS DE LOS PILOTOS
			//
            Race rLasVegas = new Race(new DateTime(2026, 11, 22), 50, f12026, cLasVegas); // 2622, 
            SaveRace(rLasVegas);
            Race rLosail = new Race(new DateTime(2026, 11, 29), 57, f12026, cLosail); // 2623, 
            SaveRace(rLosail);
            Race rYas = new Race(new DateTime(2026, 12, 6), 58, f12026, cYas); // 2624, 
            SaveRace(rYas);
            // Dos carrera posteriores para las pruebas tanto en la entrega final como en la recuperación
            Race rTest1 = new Race(new DateTime(2027, 2, 21), 66, f12026, cCatalunya); // 2629, 
            SaveRace(rTest1);
            Race rTest2 = new Race(new DateTime(2027, 2, 28), 66, f12026, cCatalunya); // 2630, 
            SaveRace(rTest2);

            Team redBull = new Team("Milton Key, Reino Unido", "Oracle Red Bull Racing", "Laurent Mekies");
            SaveTeam(redBull);
            Team aston = new Team("Silverstone, Reino Unido", "Aston Martin Aramco Formula One", "Adrian Newey");
            SaveTeam(aston);
            Team ferrari = new Team("Maranello, Italia", "Scuderia Ferrari HP", "Fred Vasseur");
            SaveTeam(ferrari);
            Team mercedes = new Team("Brakley, Reino Unido", "Mercedes-AMG Petronas Formula One", "Toto Wolf");
            SaveTeam(mercedes);

        }

        private void SaveF1Championship(F1Championship championship)
        {
            // Restricción: No pueden haber dos campeonatos en el mismo año
            if (dal.GetById<F1Championship>(championship.Year) == null)
            {
                dal.Insert<F1Championship>(championship);
                dal.Commit();
            }
            else throw new ServiceException("F1Championship already exists");
        }

        private void SaveCircuit(Circuit circuit)
        {
            // Restricción: No puede haber dos circuitos con el mismo nombre
            //if (!dal.GetWhere<Circuit>(x => x.Name == circuit.Name).Any())
            if (dal.GetById<Circuit>(circuit.Name) == null)
            {
                dal.Insert<Circuit>(circuit);
                dal.Commit();
            }
            else throw new ServiceException("Circuit with Name " + circuit.Name + " already exists");
        }

        private void SaveRace(Race race)
        {
            // Restricción: No puede haber dos carrera en la misma fecha
            if (!dal.GetWhere<Race>(x => x.Date == race.Date).Any())
            {
                dal.Insert<Race>(race);
                dal.Commit();
            }
            else throw new ServiceException("There is already a race on date " + race.Date);
        }

        private void SaveTeam(Team team)
        {
            // Restricción: No puede haber dos equipos con el mismo nombre
            if (dal.GetById<Team>(team.Name) == null)
            {
                dal.Insert<Team>(team);
                dal.Commit();
            }
            else throw new ServiceException("Team with Name " + team.Name + " already exists");
        }

        //
        // Resto de métodos necesarios para el servicio
        //

        //Caso 1
        public void SaveDriver(Driver driver)
        {
            // Comprobamos si ya existe el piloto
            if (dal.GetById<Driver>(driver.Code) == null)
            {
                dal.Insert<Driver>(driver);
                dal.Commit();
            }
            else
            {
                throw new ServiceException("El piloto ya existe.");
            }
        }




        // Caso 2: Contratar un piloto en un equipo

        public ICollection<Team> GetAllTeams()
        {
            return dal.GetAll<Team>().OrderBy(t => t.Name).ToList();
        }

        public ICollection<Driver> GetDriversWithoutTeamToday()
        {
            return dal.GetAll<Driver>()
                      .Where(d => !d.HasTeamOn(DateTime.Today))
                      .OrderBy(d => d.Name)
                      .ToList();
        }

        public void HireDriver(Team team, Driver driver, DriverRole role, DateTime start, DateTime endContract)
        {
            if (team == null || driver == null)
                throw new ServiceException("Debe seleccionar un equipo y un piloto.");
            if (dal.GetById<Team>(team.Name) == null)
                throw new ServiceException("El equipo " + team.Name + " no existe.");
            if (dal.GetById<Driver>(driver.Code) == null)
                throw new ServiceException("El piloto " + driver.Code + " no existe.");
            if (start.Date > endContract.Date)
                throw new ServiceException("La fecha de inicio del contrato no puede ser posterior a la de finalización.");
            if (start.Date > DateTime.Today || endContract.Date < DateTime.Today)
                throw new ServiceException("Las fechas del contrato deben incluir el día de hoy.");
            if (driver.HasTeamOn(DateTime.Today))
                throw new ServiceException("El piloto " + driver.Code + " ya tiene contrato en vigor con un equipo.");

            Contract contract = new Contract(endContract, role, start, driver, team);
            driver.Contracts.Add(contract);
            team.Contracts.Add(contract);

            dal.Insert<Contract>(contract);
            dal.Commit();
        }

        // Fin del Caso 2


        // Caso 3: Inscribir un piloto en una carrera

        public ICollection<Race> GetPendingRaces()
        {
            return dal.GetAll<Race>()
                      .Where(r => r.IsPending(DateTime.Today))
                      .OrderBy(r => r.Date)
                      .ToList();
        }

        public ICollection<Driver> GetRegisteredDrivers(Race race)
        {
            CheckPendingRace(race);
            return race.GetRegisteredDrivers();
        }

        public ICollection<Driver> GetAvailableDrivers(Race race)
        {
            CheckPendingRace(race);
            return dal.GetAll<Driver>()
                      .Where(d => GetRegistrationProblem(race, d) == null)
                      .OrderBy(d => d.Name)
                      .ToList();
        }

        public void RegisterDriverInRace(Race race, Driver driver)
        {
            CheckPendingRace(race);
            if (driver == null)
                throw new ServiceException("Debe seleccionar un piloto.");

            string problem = GetRegistrationProblem(race, driver);
            if (problem != null)
                throw new ServiceException(problem);

            Contract contract = driver.GetContractOn(DateTime.Today);
            Participation participation = new Participation(contract, race);
            race.Participations.Add(participation);
            contract.Participations.Add(participation);

            dal.Insert<Participation>(participation);
            dal.Commit();
        }

        public void UnregisterDriverFromRace(Race race, Driver driver)
        {
            CheckPendingRace(race);
            if (driver == null)
                throw new ServiceException("Debe seleccionar un piloto.");

            Participation participation = race.GetParticipationOf(driver);
            if (participation == null)
                throw new ServiceException("El piloto " + driver.Code + " no está inscrito en esta carrera.");
            if (participation.Events.Any() || participation.Penalties.Any())
                throw new ServiceException("No se puede eliminar la participación: ya tiene eventos o sanciones registrados.");

            race.Participations.Remove(participation);
            participation.Contract.Participations.Remove(participation);

            dal.Delete<Participation>(participation);
            dal.Commit();
        }

        private void CheckPendingRace(Race race)
        {
            if (race == null)
                throw new ServiceException("Debe seleccionar una carrera.");
            if (!race.IsPending(DateTime.Today))
                throw new ServiceException("La carrera ya se ha disputado.");
        }

        // Devuelve null si el piloto se puede inscribir en la carrera, o el motivo por el que no
        private string GetRegistrationProblem(Race race, Driver driver)
        {
            if (race.IsDriverRegistered(driver))
                return "El piloto " + driver.Code + " ya está inscrito en esta carrera.";

            Contract contract = driver.GetContractOn(DateTime.Today);
            if (contract == null)
                return "El piloto " + driver.Code + " no tiene contrato en vigor.";

            if (race.CountParticipantsOf(contract.Team) >= Race.MaxDriversPerTeam)
                return "El equipo " + contract.Team.Name + " ya ha inscrito " + Race.MaxDriversPerTeam + " pilotos en esta carrera.";

            return null;
        }

        // Fin del Caso 3


        // Caso 4
        public ICollection<Race> GetAllRaces()
        {
            return dal.GetAll<Race>().ToList();
        }

        public ICollection<Participation> GetParticipationsByRace(Race carrera)
        {
            if (carrera == null) throw new ServiceException("Debe elegir una carrera.");
            return carrera.Participations;
        }

        public void AddEvent(String descripcion, int vuelta, DateTime fecha, IncidentType tipo, Race carrera, ICollection<Participation> participantes)
        {
            if (carrera == null)
            {
                throw new ServiceException("Debe especificarse una carrera válida.");
            }

            if (participantes == null  ||  participantes.Count == 0)
            {
                throw new ServiceException("Debe haber al menos un piloto involucrado en el evento.");
            }

            Event nuevoEvento;

            if (tipo == IncidentType.None)
            {
                // Si no hay incidentes, creamos un evento normal
                nuevoEvento = new Event(descripcion, vuelta, fecha, carrera);
            } else
            {
                // Si hay incidentes, creamos un evento Noted con el tipo de incidente
                nuevoEvento = new Noted(descripcion, vuelta, fecha, tipo, carrera);
            }

            // Vinculamos todos los participantes al evento
            foreach (Participation p in participantes)
            {
                nuevoEvento.AddParticipant(p);
            }

            dal.Insert<Event>(nuevoEvento);
            dal.Commit();
        }

        // Fin del Caso 4

        // Caso 5
        public ICollection<Noted> GetNotedEventsNotInvestigated(Race carrera)
        {
            if (carrera == null) throw new ServiceException("Debe elegir una carrera.");

            return carrera.Events.OfType<Noted>()
                .Where(n => n.Investigated == UnderInvestigation.None)
                .OrderBy(n => n.TimeStamp)
                .ToList();
        }

        public void ReviewEvent(Noted evento, bool investigar)
        {
            if (evento == null)
            {
                throw new ServiceException("Debe elegir un evento.");
            }

            if (evento.Investigated != UnderInvestigation.None)
            {
                throw new ServiceException("El evento ya ha sido revisado.");
            }

            if (investigar)
            {
                evento.Investigated = UnderInvestigation.Yes;
            } else
            {
                evento.Investigated = UnderInvestigation.NotNecessary;
            }

            dal.Commit();
        }

        // Fin del Caso 5

        // Caso 6
        public ICollection<Noted> GetInvestigatedEventsWithoutPenalty(Race carrera)
        {
            if (carrera == null) throw new ServiceException("Debe elegir una carrera.");

            return carrera.Events.OfType<Noted>()
                .Where(n => n.Investigated == UnderInvestigation.Yes && n.Penalty == null)
                .OrderBy(n => n.TimeStamp)
                .ToList();
        }

        public void NoPenaltyEvent(Noted evento)
        {
            if (evento == null)
            {
                throw new ServiceException("Debe elegir un evento.");
            }

            if (evento.Investigated != UnderInvestigation.Yes)
            {
                throw new ServiceException("El evento no está bajo investigación.");
            }

            if (evento.Penalty != null)
            {
                throw new ServiceException("El evento ya tiene un castigo registrado.");
            }

            Participation participante = evento.InvolvedParticipants.FirstOrDefault();

            if (participante == null)
            {
                throw new ServiceException("El evento no tiene pilotos involucrados.");
            }

            Penalty castigo = new Penalty(PenaltyApplication.None, PenaltyType.NoFurtherAction, evento, participante);
            evento.Penalty = castigo;

            dal.Insert<Penalty>(castigo);
            dal.Commit();
        }

        // Fin del Caso 6

        // Caso 7
        public void PenalizeEvent(Noted evento, Participation participante, PenaltyType tipo, PenaltyApplication aplicacion)
        {
            if (evento == null)
            {
                throw new ServiceException("Debe elegir un evento.");
            }

            if (evento.Investigated != UnderInvestigation.Yes)
            {
                throw new ServiceException("El evento no está bajo investigación.");
            }

            if (evento.Penalty != null)
            {
                throw new ServiceException("El evento ya tiene un castigo registrado.");
            }

            if (participante == null || !evento.InvolvedParticipants.Contains(participante))
            {
                throw new ServiceException("Debe elegir un piloto implicado en el evento.");
            }

            if (tipo == PenaltyType.NoFurtherAction)
            {
                throw new ServiceException("Debe elegir un tipo de castigo.");
            }

            if (aplicacion == PenaltyApplication.None)
            {
                throw new ServiceException("Debe indicar si el castigo se aplica al piloto o al equipo.");
            }

            Penalty castigo = new Penalty(aplicacion, tipo, evento, participante);
            evento.Penalty = castigo;

            dal.Insert<Penalty>(castigo);
            dal.Commit();
        }
        // Fin del Caso 7

        // Caso 8
        public ICollection<Penalty> GetRacePenalties(Race carrera)
        {
            if (carrera == null)
            {
                throw new ServiceException("Debe elegir una carrera.");
            }

            return carrera.Events
                .OfType<Noted>()
                .Where(evento => evento.Penalty != null
                              && evento.Penalty.Type != PenaltyType.NoFurtherAction)
                .OrderBy(evento => evento.TimeStamp)
                .Select(evento => evento.Penalty)
                .ToList();
        }
        // Fin del Caso 8
    }
}