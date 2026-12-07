using F1Gest.Entities;
using F1Gest.Persistence;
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
    public partial class F1GestApp : Form
    {
        protected IF1GestService service = null;

        public F1GestApp()
        {
            InitializeComponent();
        }

        public F1GestApp(IF1GestService s)
        {
            InitializeComponent();
            service = s;
        }

        private void F1GestApp_Load(object sender, EventArgs e)
        {

        }

        private void reviewEventToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ReviewEventForm(service).ShowDialog();
        }

        private void investigateEventToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new InvestigateAndPenalizeForm(service).ShowDialog();
        }

        private void administradorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void lToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var formulario = new PenaltiesListForm(service))
            {
                formulario.ShowDialog(this);
            }
        }


        private void inscribirPilotoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InscribirPiloto form = new InscribirPiloto(service);
            form.ShowDialog();
        }

        private void añadirEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AddEvent(service).ShowDialog();
        }

        // FALTA: inicializar la BD (menú Base de datos)
        // service.DBInitialization();

        // FALTA: formulario nuevo piloto (menú Administrador)
        // new NewDriverForm(service).ShowDialog();

        // FALTA: formulario contratar piloto (menú Administrador)
        // new HireDriverForm(service).ShowDialog();

        // FALTA: formulario inscribir piloto (menú Administrador)
        // new EnrollDriverForm(service).ShowDialog();

        // FALTA: formulario añadir evento (menú Comisario)
        // new AddEventForm(service).ShowDialog();

        // FALTA: formulario listado de sancionados (menú Administrador)
        // new PenaltiesListForm(service).ShowDialog();

    }
}
