using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class ajout_patient: Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public ajout_patient()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text))
            {
                MessageBox.Show("Veuillez remplir au moins le Nom, Prénom, Email et Mot de passe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AjouterNouveauPatient();
        }

            private void AjouterNouveauPatient()
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        connection.Open();

                        // Vérifier si l'email existe déjà
                        OleDbCommand checkEmailCmd = new OleDbCommand("SELECT COUNT(*) FROM Utilisateurs WHERE Email = ?", connection);
                        checkEmailCmd.Parameters.AddWithValue("?", textBox6.Text);
                        int emailExists = (int)checkEmailCmd.ExecuteScalar();

                        if (emailExists > 0)
                        {
                            MessageBox.Show("Cet email est déjà utilisé. Veuillez en choisir un autre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Insérer l'utilisateur
                        string queryUtilisateur = "INSERT INTO Utilisateurs (Nom, Prenom, Email, MotDePasse, Role) VALUES (?, ?, ?, ?, ?)";
                        OleDbCommand cmdUtilisateur = new OleDbCommand(queryUtilisateur, connection);
                        cmdUtilisateur.Parameters.AddWithValue("?", textBox1.Text);
                        cmdUtilisateur.Parameters.AddWithValue("?", textBox2.Text);
                        cmdUtilisateur.Parameters.AddWithValue("?", textBox6.Text);
                        cmdUtilisateur.Parameters.AddWithValue("?", textBox7.Text);
                        cmdUtilisateur.Parameters.AddWithValue("?", "patient");
                        cmdUtilisateur.ExecuteNonQuery();

                        // Récupérer l'ID de l'utilisateur nouvellement inséré
                        OleDbCommand getIdUtilisateurCmd = new OleDbCommand("SELECT @@IDENTITY", connection);
                        int idUtilisateur = Convert.ToInt32(getIdUtilisateurCmd.ExecuteScalar());

                        // Insérer le patient (y compris Nom et Prénom)
                        string queryPatient = "INSERT INTO Patients (IdPatient, Nom, Prenom, DateNaissance, GroupeSanguin, Adresse, Telephone, IdUtilisateur) VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                        OleDbCommand cmdPatient = new OleDbCommand(queryPatient, connection);
                        cmdPatient.Parameters.AddWithValue("?", idUtilisateur);
                        cmdPatient.Parameters.AddWithValue("?", textBox1.Text);
                        cmdPatient.Parameters.AddWithValue("?", textBox2.Text);
                        cmdPatient.Parameters.AddWithValue("?", dateTimePicker1.Value.ToShortDateString());
                        cmdPatient.Parameters.AddWithValue("?", textBox5.Text);
                        cmdPatient.Parameters.AddWithValue("?", textBox4.Text);
                        cmdPatient.Parameters.AddWithValue("?", textBox3.Text);
                        cmdPatient.Parameters.AddWithValue("?", idUtilisateur);
                        cmdPatient.ExecuteNonQuery();

                        MessageBox.Show("Patient ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de l'ajout : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); // Créer une instance du formulaire
            form2.Show();  // Afficher le nouveau formulaire
            this.Hide();  // Masquer le formulaire actuel
        }
    }
    }
