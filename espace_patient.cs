using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class espace_patient : Form
    {
        public espace_patient()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prendre_rendezvous prendre_Rendezvous = new prendre_rendezvous();
            prendre_Rendezvous.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            voir_rendezvous voir_Rendezvous = new voir_rendezvous();
            voir_Rendezvous.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            voir_dossier voir_Dossier = new voir_dossier();
            voir_Dossier.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            voir_factures voir_Factures = new voir_factures();
            voir_Factures.Show();
            this.Hide();
        }
    }
}
