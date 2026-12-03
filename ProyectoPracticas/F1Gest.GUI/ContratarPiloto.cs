using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1Gest.GUI
{
    public partial class ContratarPiloto : Form
    {
        public ContratarPiloto()
        {
            InitializeComponent();
        }

        protected IF1GestService service = null;
        public ContratarPiloto(IF1GestService s)
        {
            this.service = s;
        }

        private void ContratarPiloto_Load(object sender, EventArgs e)
        {
            CargarListas();
        }

        private void CargarListas()
        {
            try
            {
                var listaEquipos = service.GetAllTeams().ToList();
                var listaPilotos = service.GetDriversWithoutTeamToday().ToList();

                equipos.DataSource = null;
                equipos.DisplayMember = "Name";
                equipos.DataSource = listaEquipos;

                pilotos.DataSource = null;
                pilotos.DisplayMember = "Name";
                pilotos.DataSource = listaPilotos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar los datos: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private DriverRole? ObtenerRolSeleccionado()
        { 
            if (radioButton1.Checked) return DriverRole.Main;
            if (radioButton2.Checked) return DriverRole.Secondary;
            if (radioButton3.Checked) return DriverRole.Reserve;
            if (radioButton4.Checked) return DriverRole.Equal;

            MessageBox.Show(
                "Selecciona un rol para el piloto.",
                "Rol requerido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return null;
        }

        private void contratar_Click(object sender, EventArgs e)
        {
            try
            {
                Team equipoSeleccionado = equipos.SelectedItem as Team;
                Driver pilotoSeleccionado = pilotos.SelectedItem as Driver;

                if (equipoSeleccionado == null || pilotoSeleccionado == null)
                {
                    MessageBox.Show(
                        "Selecciona un equipo y un piloto.",
                        "Selección requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DriverRole? rolNullable = ObtenerRolSeleccionado();
                if (rolNullable == null)
                {
                    return;
                }

                DriverRole rol = rolNullable.Value;
                DateTime fecInicio = fechaIni.Value.Date;
                DateTime fecFin = fechaFin.Value.Date;

                //relegamos a servicio
                service.HireDriver(equipoSeleccionado, pilotoSeleccionado, rol, fecInicio, fecFin);

                MessageBox.Show(
                    "Piloto contratado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarListas();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                //si el piloto no existe, te lleva a crear piloto
                if (ex.Message.Contains("no existe"))
                {
                    var respuesta = MessageBox.Show(
                        "¿Quieres crear el piloto ahora?",
                        "Piloto no encontrado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        using (NewDriver formNuevoPiloto = new NewDriver())
                        {
                            if (formNuevoPiloto.ShowDialog() == DialogResult.OK)
                            {
                                CargarListas();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al contratar al piloto: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
