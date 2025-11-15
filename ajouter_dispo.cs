using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class ajouter_dispo : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";

        public ajouter_dispo()
        {
            InitializeComponent();
            ChargerMedecins();
        }

        private void ChargerMedecins()
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    OleDbCommand cmd = new OleDbCommand("SELECT IdMedecin, Nom FROM Medecins", connection);
                    OleDbDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBox1.Items.Add(new KeyValuePair<int, string>((int)reader["IdMedecin"], reader["Nom"].ToString()));
                    }

                    comboBox1.DisplayMember = "Value";
                    comboBox1.ValueMember = "Key";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                int idMedecin = ((KeyValuePair<int, string>)comboBox1.SelectedItem).Key;
                string jour = dateTimePicker3.Value.ToShortDateString();
                string heureDebut = dateTimePicker1.Value.ToString("HH:mm");
                string heureFin = dateTimePicker2.Value.ToString("HH:mm");

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string query = "INSERT INTO dispoMedecin (IdMedecin, jr_semaine, heur_deb, heur_fin) VALUES (?, ?, ?, ?)";
                        OleDbCommand cmd = new OleDbCommand(query, connection);
                        cmd.Parameters.AddWithValue("?", idMedecin);
                        cmd.Parameters.AddWithValue("?", jour);
                        cmd.Parameters.AddWithValue("?", heureDebut);
                        cmd.Parameters.AddWithValue("?", heureFin);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Disponibilité ajoutée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un médecin.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); // Créer une instance du formulaire
            form2.Show();  // Afficher le nouveau formulaire
            this.Hide();  // Masquer le formulaire actuel
        }

        private void ajouter_dispo_Load(object sender, EventArgs e)
        {

        }
    }
}
