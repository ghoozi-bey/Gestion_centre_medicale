using gestion_centre_medicale;
using System;
using System.Data.OleDb;
using System.Text;
using System.Windows.Forms;

namespace GestionCentreMedical
{
    public partial class modif_med : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";

        public modif_med()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int idMedecin))
            {
                ModifierMedecin(idMedecin);
            }
            else
            {
                MessageBox.Show("Veuillez entrer un ID de médecin valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ModifierMedecin(int idMedecin)
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = connection;

                    // 1. Récupérer l'IdUtilisateur depuis la table Medecins
                    cmd.CommandText = "SELECT IdUtilisateur FROM Medecins WHERE IdMedecin = ?";
                    cmd.Parameters.AddWithValue("?", idMedecin);
                    object idUtilisateurObj = cmd.ExecuteScalar();

                    if (idUtilisateurObj == null)
                    {
                        MessageBox.Show("Médecin introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int idUtilisateur = Convert.ToInt32(idUtilisateurObj);

                    // 2. Mettre à jour Medecins
                    cmd.Parameters.Clear();
                    StringBuilder updateMedecinQuery = new StringBuilder("UPDATE Medecins SET ");
                    bool hasMedecinUpdate = false;

                    if (!string.IsNullOrWhiteSpace(textBox3.Text))
                    {
                        updateMedecinQuery.Append("Specialite = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox3.Text);
                        hasMedecinUpdate = true;
                    }
                    if (!string.IsNullOrWhiteSpace(textBox4.Text))
                    {
                        updateMedecinQuery.Append("NumeroLicence = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox4.Text);
                        hasMedecinUpdate = true;
                    }
                    if (!string.IsNullOrWhiteSpace(textBox7.Text))
                    {
                        updateMedecinQuery.Append("Nom = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox7.Text);
                        hasMedecinUpdate = true;
                    }
                    if (!string.IsNullOrWhiteSpace(textBox2.Text))
                    {
                        updateMedecinQuery.Append("Prenom = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox2.Text);
                        hasMedecinUpdate = true;
                    }

                    if (hasMedecinUpdate)
                    {
                        updateMedecinQuery.Length -= 2; // Enlève la dernière virgule
                        updateMedecinQuery.Append(" WHERE IdMedecin = ?");
                        cmd.Parameters.AddWithValue("?", idMedecin);

                        cmd.CommandText = updateMedecinQuery.ToString();
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Mettre à jour Utilisateurs
                    cmd.Parameters.Clear();
                    StringBuilder updateUtilisateurQuery = new StringBuilder("UPDATE Utilisateurs SET ");
                    bool hasUtilisateurUpdate = false;

                    if (!string.IsNullOrWhiteSpace(textBox7.Text))
                    {
                        updateUtilisateurQuery.Append("Nom = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox7.Text);
                        hasUtilisateurUpdate = true;
                    }
                    if (!string.IsNullOrWhiteSpace(textBox2.Text))
                    {
                        updateUtilisateurQuery.Append("Prenom = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox2.Text);
                        hasUtilisateurUpdate = true;
                    }
                    if (!string.IsNullOrWhiteSpace(textBox5.Text))
                    {
                        updateUtilisateurQuery.Append("Email = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox5.Text);
                        hasUtilisateurUpdate = true;
                    }
                    if (!string.IsNullOrWhiteSpace(textBox6.Text))
                    {
                        updateUtilisateurQuery.Append("MotDePasse = ?, ");
                        cmd.Parameters.AddWithValue("?", textBox6.Text);
                        hasUtilisateurUpdate = true;
                    }

                    if (hasUtilisateurUpdate)
                    {
                        updateUtilisateurQuery.Length -= 2; // Enlève la dernière virgule
                        updateUtilisateurQuery.Append(" WHERE IdUtilisateur = ?");
                        cmd.Parameters.AddWithValue("?", idUtilisateur);

                        cmd.CommandText = updateUtilisateurQuery.ToString();
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Afficher le succès général (quand tout est OK)
                    MessageBox.Show("Médecin et informations utilisateur modifiés avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

