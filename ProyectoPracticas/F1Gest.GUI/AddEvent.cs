using F1Gest.Entities;
using F1Gest.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F1Gest.GUI
{
    public partial class AddEvent : F1GestFormBase
    {
        // Caso 4
        public AddEvent()
        {
            InitializeComponent();
        }

        public AddEvent(IF1GestService service) : base(service) 
        { 
            InitializeComponent(); 
        }

        private void AddEvent_Load(object sender, EventArgs e)
        {
            try
            { 
                // Carga todas las carreras
                cbRaces.DataSource = service.GetAllRaces(); 
                cbIncidentType.DataSource = Enum.GetValues(typeof(IncidentType)); 
                dtpTimeStamp.Value = DateTime.Now; 
            } 
            catch (ServiceException ex) 
            { 
                MessageBox.Show(ex.Message, "Error al cargar datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            }
        }

        private void cbRaces_SelectedIndexChanged(object sender, EventArgs e)
        {
            Race selectedRace = cbRaces.SelectedItem as Race; 
            if (selectedRace != null)
            {
                try
                {  
                     
                    var participations = service.GetParticipationsByRace(selectedRace).ToList(); 
                    clbParticipants.DataSource = participations; 
                } 
                catch (ServiceException ex) 
                { 
                    MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                } 
            } 
            else 
            { 
                clbParticipants.DataSource = null; 
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Race selectedRace = cbRaces.SelectedItem as Race;
                string description = txtDescription.Text.Trim();
                int lap = (int)numLap.Value;
                DateTime timeStamp = dtpTimeStamp.Value;
                IncidentType incidentType = (IncidentType)cbIncidentType.SelectedItem;

                List<Participation> selectedParticipants = new List<Participation>();
                foreach (var item in clbParticipants.CheckedItems)
                {
                    selectedParticipants.Add((Participation)item);
                }

                service.AddEvent(description, lap, timeStamp, incidentType, selectedRace, selectedParticipants);

                MessageBox.Show("Evento registrado con éxito en la carrera.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close(); 
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error al guardar el evento",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cbIncidentType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
