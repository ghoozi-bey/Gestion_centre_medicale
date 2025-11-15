using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Bouton pour valider les informations et passer à Form2
        private void button1_Click(object sender, EventArgs e)
        {
            string Email = textBox2.Text;
            string MDP = textBox1.Text;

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
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Cet utilisateur n'existe pas dans la base de données, vous ne pouvez pas continuer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Méthode pour vérifier si un utilisateur existe déjà dans la base de données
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
                string req = "SELECT COUNT(*) FROM Utilisateurs WHERE Email = ? AND MotDePasse = ?";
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
            Form3 form3 = new Form3(); // Créer une instance du formulaire
            form3.Show();  // Afficher le nouveau formulaire
            this.Hide();  // Masquer le formulaire actuel
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

