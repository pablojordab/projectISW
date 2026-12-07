using F1Gest.Entities;
using F1Gest.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace F1Gest.GUI
{
    public partial class InvestigateAndPenalizeForm : Form
    {
        protected IF1GestService service = null;
        private List<Race> races;
        private List<Noted> events;
        private List<Participation> participants;

        public InvestigateAndPenalizeForm()
        {
            InitializeComponent();

            foreach (DataGridViewColumn column in eventsDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        public InvestigateAndPenalizeForm(IF1GestService s) : this()
        {
            this.service = s;
            LoadData();
        }

        private void LoadData()
        {
            races = service.GetAllRaces().OrderBy(race => race.Date).ToList();

            foreach (Race race in races)
            {
                racesComboBox.Items.Add(
                    race.Circuit.Name + " - " + race.Date.ToShortDateString());
            }

            foreach (PenaltyType type in Enum.GetValues(typeof(PenaltyType)))
            {
                if (type != PenaltyType.NoFurtherAction)
                {
                    penaltyTypeComboBox.Items.Add(type);
                }
            }

            foreach (PenaltyApplication application in Enum.GetValues(typeof(PenaltyApplication)))
            {
                if (application != PenaltyApplication.None)
                {
                    applicationComboBox.Items.Add(application);
                }
            }
        }

        private void LoadEvents()
        {
            int raceIndex = racesComboBox.SelectedIndex;

            if (races == null || raceIndex < 0 || raceIndex >= races.Count)
            {
                events = new List<Noted>();
            }
            else
            {
                events = service.GetInvestigatedEventsWithoutPenalty(races[raceIndex])
                    .ToList();
            }

            BindingList<object> eventRows = new BindingList<object>();

            foreach (Noted raceEvent in events)
            {
                eventRows.Add(new
                {
                    ds_Lap = raceEvent.Lap,
                    ds_Time = raceEvent.TimeStamp,
                    ds_Type = raceEvent.IncidentType,
                    ds_Description = raceEvent.Description,
                    ds_Drivers = string.Join(", ",
                        raceEvent.InvolvedParticipants.Select(p => p.Contract.Driver.Code))
                });
            }

            eventsBindingSource.DataSource = eventRows;
            LoadParticipants();
        }

        private void LoadParticipants()
        {
            Noted selectedEvent = GetSelectedEvent();

            participants = selectedEvent == null
                ? new List<Participation>()
                : selectedEvent.InvolvedParticipants.ToList();

            driversComboBox.Items.Clear();

            foreach (Participation participant in participants)
            {
                driversComboBox.Items.Add(participant.Contract.Driver.Code);
            }
        }

        private Noted GetSelectedEvent()
        {
            DataGridViewRow row = eventsDataGridView.CurrentRow;

            if (events == null || row == null || row.Index < 0 || row.Index >= events.Count)
            {
                return null;
            }

            return events[row.Index];
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void racesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void eventsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            LoadParticipants();
        }

        private void penalizeButton_Click(object sender, EventArgs e)
        {
            if (racesComboBox.SelectedIndex < 0)
            {
                return;
            }

            Participation participant = driversComboBox.SelectedIndex < 0
                ? null
                : participants[driversComboBox.SelectedIndex];

            PenaltyType type = penaltyTypeComboBox.SelectedItem == null
                ? PenaltyType.NoFurtherAction
                : (PenaltyType)penaltyTypeComboBox.SelectedItem;

            PenaltyApplication application = applicationComboBox.SelectedItem == null
                ? PenaltyApplication.None
                : (PenaltyApplication)applicationComboBox.SelectedItem;

            try
            {
                service.PenalizeEvent(GetSelectedEvent(), participant, type, application);
                LoadEvents();
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void noPenaltyButton_Click(object sender, EventArgs e)
        {
            if (racesComboBox.SelectedIndex < 0)
            {
                return;
            }

            try
            {
                service.NoPenaltyEvent(GetSelectedEvent());
                LoadEvents();
            }
            catch (ServiceException ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}
