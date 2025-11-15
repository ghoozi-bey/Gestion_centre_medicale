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
    public partial class suivi_consultations : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public suivi_consultations()
        {
            InitializeComponent();
            ChargerConsultationsParMedecin();
            ChargerConsultationsParSpecialite();
        }

        private void ChargerConsultationsParMedecin()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                SELECT 
                    Medecins.nom, 
                    Medecins.prenom,
                    COUNT(RendezVous.IdRendezVous) AS NombreConsultations
                FROM RendezVous 
                INNER JOIN Medecins ON RendezVous.IdMedecin = Medecins.IdMedecin
                WHERE RendezVous.Statut = 'Consulté'
                GROUP BY Medecins.nom, Medecins.prenom
                ORDER BY COUNT(RendezVous.IdRendezVous) DESC;", conn))
                    {
                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des consultations par médecin :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerConsultationsParSpecialite()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                SELECT 
                    Medecins.Specialite,
                    COUNT(RendezVous.IdRendezVous) AS NombreConsultations
                FROM RendezVous 
                INNER JOIN Medecins ON RendezVous.IdMedecin = Medecins.IdMedecin
                WHERE RendezVous.Statut = 'Consulté'
                GROUP BY Medecins.Specialite
                ORDER BY COUNT(RendezVous.IdRendezVous) DESC;", conn))
                    {
                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                        dataGridView2.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des consultations par spécialité :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
