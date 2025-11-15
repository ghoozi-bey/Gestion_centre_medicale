using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class faire_consultation : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";

        public faire_consultation()
        {
            InitializeComponent();
            ChargerRendezVousDuJour();
        }

        private void ChargerRendezVousDuJour()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                        SELECT 
                            RendezVous.IdRendezVous, 
                            Patients.Nom & ' ' & Patients.Prenom AS NomPatient,
                            FORMAT(RendezVous.DateRendezVous, 'hh:nn') AS Heure,
                            RendezVous.Statut
                        FROM RendezVous
                        INNER JOIN Patients ON RendezVous.IdPatient = Patients.IdPatient
                        WHERE RendezVous.IdMedecin = ?
                          AND FORMAT(RendezVous.DateRendezVous, 'yyyy-mm-dd') = ?
                          AND RendezVous.Statut = 'Réservé'
                        ORDER BY RendezVous.DateRendezVous;", conn))
                    {
                        cmd.Parameters.AddWithValue("?", SessionMedecin.IdMedecin);
                        cmd.Parameters.AddWithValue("?", DateTime.Today.ToString("yyyy-MM-dd"));

                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        dataGridView1.DataSource = dt;

                        if (dataGridView1.Columns.Contains("IdRendezVous"))
                            dataGridView1.Columns["IdRendezVous"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des rendez-vous :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un rendez-vous.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idRendezVousObj = dataGridView1.CurrentRow.Cells["IdRendezVous"].Value;

            if (idRendezVousObj == null || idRendezVousObj == DBNull.Value)
            {
                MessageBox.Show("Sélection invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(idRendezVousObj.ToString(), out int idRendezVous))
            {
                MessageBox.Show("ID rendez-vous invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();

                    // 1. Mettre à jour le statut du rendez-vous à "Consulté"
                    using (var cmdUpdate = new OleDbCommand("UPDATE RendezVous SET Statut = 'Consulté' WHERE IdRendezVous = ?", conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("?", idRendezVous);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // 2. Insérer une nouvelle facture automatiquement
                    using (var cmdInsert = new OleDbCommand("INSERT INTO Factures (IdRendezVous, Montant, StatutPaiement) VALUES (?, ?, ?)", conn))
                    {
                        cmdInsert.Parameters.AddWithValue("?", idRendezVous);
                        cmdInsert.Parameters.AddWithValue("?", 80); // Montant fixe 80dt
                        cmdInsert.Parameters.AddWithValue("?", "Impayé"); // Par défaut

                        cmdInsert.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Consultation validée et facture créée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recharger la liste après traitement
                ChargerRendezVousDuJour();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            espace_medecin espace_Medecin = new espace_medecin();
            espace_Medecin.Show();
            this.Hide();
        }
    }
}
