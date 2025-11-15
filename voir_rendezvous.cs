using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class voir_rendezvous : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";

        public voir_rendezvous()
        {
            InitializeComponent();
            ChargerRendezVous();
        }

        private void ChargerRendezVous()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                using (var cmd = new OleDbCommand(@"
            SELECT 
                R.DateRendezVous AS [Date et Heure],
                U.Nom & ' ' & U.Prenom AS [Médecin],
                R.Statut
            FROM (RendezVous R
            INNER JOIN Medecins M ON R.IdMedecin = M.IdMedecin)
            INNER JOIN Utilisateurs U ON M.IdUtilisateur = U.IdUtilisateur
            WHERE R.IdPatient = ? AND R.Statut = 'Réservé'
            ORDER BY R.DateRendezVous;", conn))
                {
                    cmd.Parameters.AddWithValue("?", SessionPatient.IdPatient);

                    var dt = new DataTable();
                    var adapter = new OleDbDataAdapter(cmd);
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des rendez-vous :\n{ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un rendez-vous à annuler.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Récupérer la date et heure du rendez-vous sélectionné
                DateTime dateRendezVous = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["Date et Heure"].Value);

                using (var conn = new OleDbConnection(_cs))
                using (var cmd = new OleDbCommand(@"
                        UPDATE RendezVous
                        SET Statut = 'Annulé'
                        WHERE IdPatient = ? AND DateRendezVous = ?;", conn))
                {
                    cmd.Parameters.AddWithValue("?", SessionPatient.IdPatient);
                    cmd.Parameters.AddWithValue("?", dateRendezVous);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Rendez-vous annulé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ChargerRendezVous(); // 🔥 Refresh automatique après annulation
                    }
                    else
                    {
                        MessageBox.Show("Impossible d'annuler le rendez-vous.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'annulation :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            espace_patient espace_Patient = new espace_patient();
            espace_Patient.Show();
            this.Hide();
        }
    }
}
