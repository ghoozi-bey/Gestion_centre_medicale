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
    public partial class supp_patient: Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public supp_patient()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
                if (int.TryParse(textBox1.Text, out int idUtilisateur))
                {
                    SupprimerPatientBDD(idUtilisateur);
                }
                else
                {
                    MessageBox.Show("Veuillez entrer un ID de patient valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void SupprimerPatientBDD(int idUtilisateur)
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        connection.Open();

                        // Vérifier si l'ID existe dans la table Patients
                        OleDbCommand checkCmd = new OleDbCommand("SELECT COUNT(*) FROM Patients WHERE IdPatient = ?", connection);
                        checkCmd.Parameters.AddWithValue("?", idUtilisateur);
                        int patientExists = (int)checkCmd.ExecuteScalar();

                        if (patientExists == 0)
                        {
                            MessageBox.Show("Aucun patient trouvé avec cet ID.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Demander confirmation avant suppression
                        DialogResult confirmation = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce patient ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (confirmation == DialogResult.No)
                        {
                            return;
                        }

                        // Supprimer le patient de la table Patients
                        OleDbCommand deletePatientCmd = new OleDbCommand("DELETE FROM Patients WHERE IdPatient = ?", connection);
                        deletePatientCmd.Parameters.AddWithValue("?", idUtilisateur);
                        deletePatientCmd.ExecuteNonQuery();

                        // Supprimer le patient de la table Utilisateurs
                        OleDbCommand deleteUserCmd = new OleDbCommand("DELETE FROM Utilisateurs WHERE IdUtilisateur = ?", connection);
                        deleteUserCmd.Parameters.AddWithValue("?", idUtilisateur);
                        deleteUserCmd.ExecuteNonQuery();

                        MessageBox.Show("Patient supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de la suppression : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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