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
    public partial class ajout_medecin : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public ajout_medecin()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AjouterNouveauMedecin();
        }

        private void AjouterNouveauMedecin()
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Vérifier si l'email existe déjà
                    OleDbCommand checkEmailCmd = new OleDbCommand("SELECT COUNT(*) FROM Utilisateurs WHERE Email = ?", connection);
                    checkEmailCmd.Parameters.AddWithValue("?", textBox3.Text);
                    int emailExists = (int)checkEmailCmd.ExecuteScalar();

                    if (emailExists > 0)
                    {
                        MessageBox.Show("Cet email est déjà utilisé. Veuillez en choisir un autre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Insérer l'utilisateur
                    string queryUtilisateur = "INSERT INTO Utilisateurs (Nom, Prenom, Email, MotDePasse, Role) VALUES (?, ?, ?, ?, ?)";
                    OleDbCommand cmdUtilisateur = new OleDbCommand(queryUtilisateur, connection);
                    cmdUtilisateur.Parameters.AddWithValue("?", textBox7.Text); // Nom
                    cmdUtilisateur.Parameters.AddWithValue("?", textBox2.Text); // Prenom
                    cmdUtilisateur.Parameters.AddWithValue("?", textBox5.Text); // Email
                    cmdUtilisateur.Parameters.AddWithValue("?", textBox6.Text); // Mot de passe
                    cmdUtilisateur.Parameters.AddWithValue("?", "Médecin"); // Rôle Médecin
                    cmdUtilisateur.ExecuteNonQuery();

                    // Récupérer l'ID nouvellement inséré
                    OleDbCommand getIdUtilisateurCmd = new OleDbCommand("SELECT @@IDENTITY", connection);
                    int idUtilisateur = Convert.ToInt32(getIdUtilisateurCmd.ExecuteScalar());

                    // Insérer le médecin
                    string queryMedecin = "INSERT INTO Medecins (IdMedecin, IdUtilisateur, Specialite, NumeroLicence, Nom, Prenom) VALUES (?, ?, ?, ?, ?, ?)";
                    OleDbCommand cmdMedecin = new OleDbCommand(queryMedecin, connection);
                    cmdMedecin.Parameters.AddWithValue("?", idUtilisateur); // IdMedecin (même que utilisateur)
                    cmdMedecin.Parameters.AddWithValue("?", idUtilisateur); // IdUtilisateur
                    cmdMedecin.Parameters.AddWithValue("?", textBox3.Text); // Spécialité
                    cmdMedecin.Parameters.AddWithValue("?", textBox4.Text); // Numéro de licence
                    cmdMedecin.Parameters.AddWithValue("?", textBox7.Text); // Nom
                    cmdMedecin.Parameters.AddWithValue("?", textBox2.Text); // Prénom
                    cmdMedecin.ExecuteNonQuery();

                    MessageBox.Show("Médecin ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'ajout : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
