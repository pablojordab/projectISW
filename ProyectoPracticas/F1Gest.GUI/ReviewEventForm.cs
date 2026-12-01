using F1Gest.Entities;
using F1Gest.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace F1Gest.GUI
{
    public partial class ReviewEventForm : F1GestFormBase
    {
        private List<Race> races;
        private List<Noted> events;

        public ReviewEventForm()
        {
            InitializeComponent();
        }

        public ReviewEventForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            races = service.GetAllRaces().OrderBy(r => r.Date).ToList();
            foreach (Race r in races)
                racesComboBox.Items.Add(r.Circuit.Name + " - " + r.Date.ToShortDateString());
        }

        // Eventos de la carrera sin revisar
        private void LoadEvents()
        {
            events = service.GetNotedEventsNotInvestigated(races[racesComboBox.SelectedIndex]).ToList();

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
        }

        private Noted GetSelectedEvent()
        {
            DataGridViewRow row = eventsDataGridView.CurrentRow;
            if (row == null || row.Index >= events.Count) return null;
            return events[row.Index];
        }

        private void Review(bool investigate)
        {
            if (racesComboBox.SelectedIndex < 0) return;

            try
            {
                service.ReviewEvent(GetSelectedEvent(), investigate);
                LoadEvents();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void racesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void investigateButton_Click(object sender, EventArgs e)
        {
            Review(true);
        }

        private void notNecessaryButton_Click(object sender, EventArgs e)
        {
            Review(false);
        }
    }
}
