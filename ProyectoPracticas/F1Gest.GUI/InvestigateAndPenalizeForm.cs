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
        }

        public InvestigateAndPenalizeForm(IF1GestService s)
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            races = service.GetAllRaces().OrderBy(r => r.Date).ToList();
            foreach (Race r in races)
                racesComboBox.Items.Add(r.Circuit.Name + " - " + r.Date.ToShortDateString());

            foreach (PenaltyType type in Enum.GetValues(typeof(PenaltyType)))
                if (type != PenaltyType.NoFurtherAction) penaltyTypeComboBox.Items.Add(type);

            foreach (PenaltyApplication application in Enum.GetValues(typeof(PenaltyApplication)))
                if (application != PenaltyApplication.None) applicationComboBox.Items.Add(application);
        }

        // Eventos investigados sin castigo
        private void LoadEvents()
        {
            events = service.GetInvestigatedEventsWithoutPenalty(races[racesComboBox.SelectedIndex]).ToList();

            BindingList<object> bindinglist = new BindingList<object>();
            foreach (Noted n in events)
                bindinglist.Add(new
                {
                    ds_Lap = n.Lap,
                    ds_Time = n.TimeStamp,
                    ds_Type = n.IncidentType,
                    ds_Description = n.Description,
                    ds_Drivers = string.Join(", ", n.InvolvedParticipants.Select(p => p.Contract.Driver.Code))
                });
            eventsBindingSource.DataSource = bindinglist;

            LoadParticipants();
        }

        // Pilotos implicados en el evento seleccionado
        private void LoadParticipants()
        {
            Noted selected = GetSelectedEvent();
            participants = selected == null ? new List<Participation>() : selected.InvolvedParticipants.ToList();

            driversComboBox.Items.Clear();
            foreach (Participation p in participants)
                driversComboBox.Items.Add(p.Contract.Driver.Code);
        }

        private Noted GetSelectedEvent()
        {
            DataGridViewRow row = eventsDataGridView.CurrentRow;
            if (events == null || row == null || row.Index >= events.Count) return null;
            return events[row.Index];
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
            if (racesComboBox.SelectedIndex < 0) return;

            // Si falta algún dato, el servicio devuelve el error
            Participation participant = driversComboBox.SelectedIndex < 0 ? null : participants[driversComboBox.SelectedIndex];
            PenaltyType type = penaltyTypeComboBox.SelectedItem == null
                ? PenaltyType.NoFurtherAction : (PenaltyType)penaltyTypeComboBox.SelectedItem;
            PenaltyApplication application = applicationComboBox.SelectedItem == null
                ? PenaltyApplication.None : (PenaltyApplication)applicationComboBox.SelectedItem;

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
            if (racesComboBox.SelectedIndex < 0) return;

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
