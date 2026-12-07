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
    public partial class InscribirPiloto : F1GestFormBase
    {
        // Caso 3
        public InscribirPiloto()
        {
            InitializeComponent();
        }

        public InscribirPiloto(IF1GestService service) : base(service)
        {
            InitializeComponent();
        }

        private void InscribirPiloto_Load(object sender, EventArgs e)
        {
            try
            { 
                // Cargar carreras pendientes en el ComboBox
                cbRaces.DataSource = service.GetPendingRaces(); 
                cbRaces.DisplayMember = "Circuit.Name"; 
                RefreshLists(); 
            } 
            catch (ServiceException ex) 
            { 
                MessageBox.Show(ex.Message, "Error al cargar", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            }
        }

        private void cbRaces_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshLists();
        }


        private void RefreshLists() 
        { 
            Race selectedRace = cbRaces.SelectedItem as Race; 
            if (selectedRace != null) { 
                try 
                {
                    lbAvailableDrivers.DataSource = service.GetAvailableDrivers(selectedRace); 
                    lbAvailableDrivers.DisplayMember = "Name"; 
                    lbRegisteredDrivers.DataSource = service.GetRegisteredDrivers(selectedRace); 
                    lbRegisteredDrivers.DisplayMember = "Name"; 
                } 
                catch (ServiceException ex) 
                { 
                    MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                } 
            } 
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try 
            { 
                Race selectedRace = cbRaces.SelectedItem as Race; 
                Driver selectedDriver = lbAvailableDrivers.SelectedItem as Driver; 
                service.RegisterDriverInRace(selectedRace, selectedDriver); 
                MessageBox.Show("Piloto inscrito con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                RefreshLists(); 
            } 
            catch (ServiceException ex) 
            { 
                MessageBox.Show(ex.Message, "Error de inscripción", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            }
        }

        private void btnUnregister_Click(object sender, EventArgs e)
        {
            try 
            { 
                Race selectedRace = cbRaces.SelectedItem as Race; 
                Driver selectedDriver = lbRegisteredDrivers.SelectedItem as Driver; 
                service.UnregisterDriverFromRace(selectedRace, selectedDriver); 
                MessageBox.Show("Inscripción eliminada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                RefreshLists(); 
            } 
            catch (ServiceException ex) 
            { 
                MessageBox.Show(ex.Message, "Error al desinscribir", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            }
        }
    }
}
