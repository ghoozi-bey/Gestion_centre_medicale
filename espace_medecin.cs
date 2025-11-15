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
    public partial class espace_medecin : Form
    {
        public espace_medecin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            voir_emploi_temps voir_emploi_temps = new voir_emploi_temps();
            voir_emploi_temps.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ajout_document ajout_document = new ajout_document();
            ajout_document.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            faire_consultation faire_Consultation = new faire_consultation();
            faire_Consultation.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
    }
}
