using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rpr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void combinacionDePinturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmpintura().ShowDialog();

        }
        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmcalculadora().ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
