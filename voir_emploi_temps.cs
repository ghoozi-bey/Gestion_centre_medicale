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
    public partial class voir_emploi_temps : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public voir_emploi_temps()
        {
            InitializeComponent();
            ChargerEmploiDuTemps();
        }
        private void ChargerEmploiDuTemps()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                SELECT 
                    R.DateRendezVous AS [Date et Heure],
                    P.Nom & ' ' & P.Prenom AS [Patient],
                    R.Statut
                FROM RendezVous R
                INNER JOIN Patients P ON R.IdPatient = P.IdPatient
                WHERE R.IdMedecin = ?
                  AND R.DateRendezVous >= Date()
                  AND R.Statut = 'Réservé'
                ORDER BY R.DateRendezVous;", conn))
                    {
                        cmd.Parameters.AddWithValue("?", SessionMedecin.IdMedecin); // ID du médecin connecté

                        var dt = new DataTable();
                        var adapter = new OleDbDataAdapter(cmd);
                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            espace_medecin espace_Medecin = new espace_medecin();
            espace_Medecin.Show();
            this.Hide();
        }
    }
}
