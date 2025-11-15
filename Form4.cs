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
    public partial class Form4: Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
                if (int.TryParse(textBox1.Text, out int idMedecin))
                {
                    SupprimerMedecin(idMedecin);
                }
                else
                {
                    MessageBox.Show("Veuillez entrer un ID de médecin valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void SupprimerMedecin(int idMedecin)
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        connection.Open();

                        // 1. Supprimer d'abord le médecin de la table Medecins
                        string deleteMedecinQuery = "DELETE FROM Medecins WHERE IdMedecin = ?";
                        using (OleDbCommand cmdMedecin = new OleDbCommand(deleteMedecinQuery, connection))
                        {
                            cmdMedecin.Parameters.AddWithValue("?", idMedecin);
                            cmdMedecin.ExecuteNonQuery();
                        }

                        // 2. Supprimer ensuite l'utilisateur associé dans la table Utilisateurs
                        string deleteUtilisateurQuery = "DELETE FROM Utilisateurs WHERE IdUtilisateur = ?";
                        using (OleDbCommand cmdUtilisateur = new OleDbCommand(deleteUtilisateurQuery, connection))
                        {
                            cmdUtilisateur.Parameters.AddWithValue("?", idMedecin);
                            cmdUtilisateur.ExecuteNonQuery();
                        }

                        MessageBox.Show("Médecin supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
