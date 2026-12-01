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
        }

        private void F1GestApp_Load(object sender, EventArgs e)
        {

        }
    }
}
