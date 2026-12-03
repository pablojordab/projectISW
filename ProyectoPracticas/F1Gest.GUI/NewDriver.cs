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
    public partial class NewDriver : Form
    {
        protected IF1GestService service = null;
        public NewDriver(IF1GestService s)
        {
            this.service = s;
        }
        public NewDriver()
        {
            InitializeComponent();
        }

        private void botonAgregarPiloto_Click(object sender, EventArgs e)
        {
            try
            {
                //Datos
                string nom = nombre.Text.Trim();
                string cod = codigo.Text.Trim();
                string nationality = nacionalidad.Text.Trim();
                string number = num.Text.Trim();

                //No ha completado algun campo
                if (string.IsNullOrWhiteSpace(nom) ||
                    string.IsNullOrWhiteSpace(cod) ||
                    string.IsNullOrWhiteSpace(nationality) ||
                    string.IsNullOrWhiteSpace(number))
                {
                    MessageBox.Show(
                        "Por favor, completa todos los campos.",
                        "Datos incompletos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //Pasa texto a numero
                if (!int.TryParse(number, out int numeroPiloto))
                {
                    MessageBox.Show(
                        "El número de piloto debe ser un número entero válido.",
                        "Formato incorrecto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //usa metodo de lógica negocio
                Driver nuevoPiloto = new Driver(cod, nom, nationality, numeroPiloto);

                //delega contacto con la persistencia a service
                service.SaveDriver(nuevoPiloto);

                MessageBox.Show(
                    "Piloto añadido correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ServiceException ex)
            {
                // Errores de regla de negocio ("El piloto ya existe." de service)
                MessageBox.Show(
                    ex.Message,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al guardar el piloto: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
