using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1Gest.GUI
{
    public partial class PenaltiesListForm : Form
    {
        protected IF1GestService service = null;

        public PenaltiesListForm()
        {
            InitializeComponent();
        }

        public PenaltiesListForm(IF1GestService s) : this()
        {
            service = s;
        }

        private void PenaltiesListForm_Load(object sender, EventArgs e)
        {
            penaltiesDataGridView.AutoGenerateColumns = false;

            try
            {
                racesComboBox.DisplayMember = "Texto";
                racesComboBox.ValueMember = "Carrera";
                racesComboBox.DataSource = service.GetAllRaces()
                    .OrderBy(carrera => carrera.Date)
                    .Select(carrera => new
                    {
                        Texto = carrera.Circuit.Name + " - " + carrera.Date.ToShortDateString(),
                        Carrera = carrera
                    })
                    .ToList();

                racesComboBox.SelectedIndex = -1;
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RacesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            penaltiesBindingSource.DataSource = null;

            Race carrera = racesComboBox.SelectedValue as Race;
            if (carrera == null)
            {
                return;
            }

            try
            {
                penaltiesBindingSource.DataSource = service.GetRacePenalties(carrera)
                    .Select(sancion => new
                    {
                        Lap = sancion.NotedEvent.Lap,
                        TimeStamp = sancion.NotedEvent.TimeStamp,
                        DriverCode = sancion.Participation.Contract.Driver.Code,
                        Description = sancion.NotedEvent.Description,
                        Application = sancion.Application,
                        PenaltyType = sancion.Type,
                        ServedDuringRace = sancion.ServedDuringRace
                    })
                    .ToList();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}