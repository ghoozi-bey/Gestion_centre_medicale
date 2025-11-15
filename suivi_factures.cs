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
    public partial class suivi_factures : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public suivi_factures()
        {
            InitializeComponent();
            ChargerToutesFacturesPayées();
            ChargerToutesFacturesImpayées();
        }

        private void ChargerToutesFacturesPayées()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                SELECT 
                    Factures.IdFacture,
                    Patients.Nom & ' ' & Patients.Prenom AS NomPatient,
                    Factures.Montant,
                    Factures.StatutPaiement,
                    Factures.DateEmission
                FROM (Factures 
                INNER JOIN RendezVous ON Factures.IdRendezVous = RendezVous.IdRendezVous)
                INNER JOIN Patients ON RendezVous.IdPatient = Patients.IdPatient
                WHERE Factures.StatutPaiement = 'Payé'
                ORDER BY Factures.DateEmission DESC;", conn))
                    {
                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        dataGridView1.DataSource = dt;

                        if (dataGridView1.Columns.Contains("IdFacture"))
                            dataGridView1.Columns["IdFacture"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des factures payées :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ChargerToutesFacturesImpayées()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                SELECT 
                    Factures.IdFacture,
                    Patients.Nom & ' ' & Patients.Prenom AS NomPatient,
                    Factures.Montant,
                    Factures.StatutPaiement,
                    Factures.DateEmission
                FROM (Factures 
                INNER JOIN RendezVous ON Factures.IdRendezVous = RendezVous.IdRendezVous)
                INNER JOIN Patients ON RendezVous.IdPatient = Patients.IdPatient
                WHERE Factures.StatutPaiement = 'Impayé'
                ORDER BY Factures.DateEmission DESC;", conn))
                    {
                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        dataGridView2.DataSource = dt;

                        if (dataGridView2.Columns.Contains("IdFacture"))
                            dataGridView2.Columns["IdFacture"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des factures impayées :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
