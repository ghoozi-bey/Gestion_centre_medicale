using GestionCentreMedical;
using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class Form2 : Form
    {
        
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ajout_medecin ajoutMedecin = new ajout_medecin();
            ajoutMedecin.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ajout_patient ajout_Patient = new ajout_patient();
            ajout_Patient.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            modif_med formModifMed = new modif_med();
            formModifMed.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            modif_patient modif_Patient = new modif_patient();
            modif_Patient.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            supp_patient supp_Patient = new supp_patient();
            supp_Patient.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ajouter_dispo ajouter_Dispo = new ajouter_dispo();
            ajouter_Dispo.Show();
            this.Hide();
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            supprimer_dispo supp_Dispo = new supprimer_dispo();
            supp_Dispo.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            suivi_factures suivi_Factures = new suivi_factures();
            suivi_Factures.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            suivi_consultations suivi_Consultations = new suivi_consultations();
            suivi_Consultations.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            analyse_tendances analyse_Tendances = new analyse_tendances();
            analyse_Tendances.Show();
            this.Hide();
        }
    }
}
