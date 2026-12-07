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
    public partial class F1GestFormBase : Form
    {
        protected IF1GestService service = null;

        public F1GestFormBase()
        {
            InitializeComponent();
        }

        public F1GestFormBase(IF1GestService s) : this()
        {
            this.service = s;
        }

    }
}
