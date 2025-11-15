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
    public partial class modif_patient: Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public modif_patient()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
                if (int.TryParse(textBox1.Text, out int idPatient))
                {
                    ModifierPatientBDD(idPatient);
                }
                else
                {
                    MessageBox.Show("Veuillez entrer un ID de patient valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void ModifierPatientBDD(int idPatient)
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        OleDbCommand cmd = new OleDbCommand();
                        cmd.Connection = connection;

                        // Mise à jour de la table Utilisateurs
                        StringBuilder updateUtilisateur = new StringBuilder("UPDATE Utilisateurs SET ");
                        bool hasUpdateUtilisateur = false;

                        if (!string.IsNullOrWhiteSpace(textBox7.Text))
                        {
                            updateUtilisateur.Append("Nom = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox7.Text);
                            hasUpdateUtilisateur = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox2.Text))
                        {
                            updateUtilisateur.Append("Prenom = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox2.Text);
                            hasUpdateUtilisateur = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox5.Text))
                        {
                            // Vérifier si l'email est déjà utilisé par un autre utilisateur
                            OleDbCommand checkEmailCmd = new OleDbCommand("SELECT COUNT(*) FROM Utilisateurs WHERE Email = ? AND IdUtilisateur <> ?", connection);
                            checkEmailCmd.Parameters.AddWithValue("?", textBox5.Text);
                            checkEmailCmd.Parameters.AddWithValue("?", idPatient);
                            int emailExists = (int)checkEmailCmd.ExecuteScalar();

                            if (emailExists > 0)
                            {
                                MessageBox.Show("Cet email est déjà utilisé par un autre utilisateur.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            updateUtilisateur.Append("Email = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox5.Text);
                            hasUpdateUtilisateur = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox6.Text))
                        {
                            updateUtilisateur.Append("MotDePasse = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox6.Text);
                            hasUpdateUtilisateur = true;
                        }

                        if (hasUpdateUtilisateur)
                        {
                            updateUtilisateur.Length -= 2; // Supprime la dernière virgule
                            updateUtilisateur.Append(" WHERE IdUtilisateur = ?");
                            cmd.Parameters.AddWithValue("?", idPatient);
                            cmd.CommandText = updateUtilisateur.ToString();
                            cmd.ExecuteNonQuery();
                        }

                        // Mise à jour de la table Patients
                        StringBuilder updatePatient = new StringBuilder("UPDATE Patients SET ");
                        bool hasUpdatePatient = false;

                        if (!string.IsNullOrWhiteSpace(textBox7.Text))
                        {
                            updatePatient.Append("Nom = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox7.Text);
                            hasUpdatePatient = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox2.Text))
                        {
                            updatePatient.Append("Prenom = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox2.Text);
                            hasUpdatePatient = true;
                        }

                        if (dateTimePicker1.Value.Date != DateTime.Now.Date)
                        {
                            updatePatient.Append("DateNaissance = ?, ");
                            cmd.Parameters.AddWithValue("?", dateTimePicker1.Value.ToShortDateString());
                            hasUpdatePatient = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox4.Text))
                        {
                            updatePatient.Append("GroupeSanguin = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox4.Text);
                            hasUpdatePatient = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox3.Text))
                        {
                            updatePatient.Append("Adresse = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox3.Text);
                            hasUpdatePatient = true;
                        }

                        if (!string.IsNullOrWhiteSpace(textBox8.Text))
                        {
                            updatePatient.Append("Telephone = ?, ");
                            cmd.Parameters.AddWithValue("?", textBox8.Text);
                            hasUpdatePatient = true;
                        }

                        if (hasUpdatePatient)
                        {
                            updatePatient.Length -= 2;
                            updatePatient.Append(" WHERE IdPatient = ?");
                            cmd.Parameters.AddWithValue("?", idPatient);
                            cmd.CommandText = updatePatient.ToString();
                            cmd.ExecuteNonQuery();
                        }

                        if (hasUpdateUtilisateur || hasUpdatePatient)
                        {
                            MessageBox.Show("Patient modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Aucune modification effectuée.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); // Créer une instance du formulaire
            form2.Show();  // Afficher le nouveau formulaire
            this.Hide();  // Masquer le formulaire actuel
        }
    }
    }


