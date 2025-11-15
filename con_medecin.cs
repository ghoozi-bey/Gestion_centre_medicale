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
    public partial class con_medecin : Form
    {
        public con_medecin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Email = textBox1.Text;
            string MDP = textBox2.Text;

            // Vérification si les champs ne sont pas vides
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(MDP))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Vérification si les données existent déjà dans la base de données
            if (VerifierUtilisateur(Email, MDP))
            {
                MessageBox.Show("Cet utilisateur existe dans la base de données.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Ouvre la deuxième fenêtre (Form2)
                espace_medecin espace_medecin = new espace_medecin();
                espace_medecin.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Cet utilisateur n'existe pas dans la base de données, vous ne pouvez pas continuer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool VerifierUtilisateur(string Email, string MDP)
        {
            bool existe = false;

            OleDbConnection conn = null;

            try
            {
                // Créer la connexion à la base de données à chaque fois
                string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
                conn = new OleDbConnection(connectionString);

                // Ouvrir la connexion
                conn.Open();

                // Requête SQL pour vérifier si un utilisateur avec le même Email et MotDePasse existe
                string req = "SELECT COUNT(*) FROM Utilisateurs WHERE Email = ? AND MotDePasse = ? AND Role LIKE 'medecin'";
                OleDbCommand cmd = new OleDbCommand(req, conn);

                // Ajouter des paramètres à la requête pour éviter l'injection SQL
                cmd.Parameters.AddWithValue("?", Email);
                cmd.Parameters.AddWithValue("?", MDP);

                // Exécuter la requête et obtenir le résultat
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                // Si le résultat est supérieur à 0, cela signifie qu'un utilisateur avec ces données existe
                if (count > 0)
                {
                    existe = true;

                    // 2) Maintenant récupérer son IdUtilisateur
                    string req2 = "SELECT IdUtilisateur FROM Utilisateurs WHERE Email = ? AND MotDePasse = ?";
                    OleDbCommand cmd2 = new OleDbCommand(req2, conn);
                    cmd2.Parameters.AddWithValue("?", Email);
                    cmd2.Parameters.AddWithValue("?", MDP);

                    int idUtilisateur = Convert.ToInt32(cmd2.ExecuteScalar());

                    SessionMedecin.IdUtilisateur = idUtilisateur;

                    // 3) Ensuite récupérer son IdMedecin dans Patients
                    string req3 = "SELECT IdMedecin FROM Medecins WHERE IdUtilisateur = ?";
                    OleDbCommand cmd3 = new OleDbCommand(req3, conn);
                    cmd3.Parameters.AddWithValue("?", idUtilisateur);

                    object result = cmd3.ExecuteScalar();
                    if (result != null)
                    {
                        int idMedecin = Convert.ToInt32(result);

                        // Tu peux le stocker dans une variable globale
                        SessionMedecin.IdMedecin = idMedecin;
                    }
                    else
                    {
                        MessageBox.Show("Erreur : Patient non trouvé pour cet utilisateur.");
                        existe = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la vérification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Fermer la connexion à la base de données
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }

            return existe;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
    }
}
