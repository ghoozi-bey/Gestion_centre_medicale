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
    public partial class Form3: Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
                // Vérifier si un rôle a été sélectionné dans le ComboBox
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Veuillez sélectionner un rôle.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Récupérer le rôle sélectionné dans le ComboBox
                string role = comboBox1.SelectedItem.ToString();

                // Ouvrir la forme correspondante en fonction du rôle
                if (role == "Admin")
                {
                    // Ouvrir Form1 pour l'admin
                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Hide(); // Optionnel : cacher Form1 après l'ouverture de Form2
                }
                else if (role == "Patient")
                {
                    // Ouvrir con_patient pour le patient
                    con_patient con_patient = new con_patient();
                    con_patient.Show();
                    this.Hide();
                }
                else if (role == "Médecin")
                {
                    // Ouvrir con_medecin pour le médecin
                    con_medecin con_medecin = new con_medecin();
                    con_medecin.Show();
                    this.Hide();
                }
            else
                {
                    MessageBox.Show("Rôle inconnu sélectionné.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
           }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}