using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class voir_factures : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";

        public voir_factures()
        {
            InitializeComponent();

            // Obliger la sélection de la ligne entière
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;

            ChargerFacturesPayées();
            ChargerFacturesImpayées();
        }


        private void ChargerFacturesPayées()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                        SELECT 
                            Factures.IdFacture,
                            Factures.Montant,
                            Factures.StatutPaiement,
                            Factures.DateEmission
                        FROM Factures
                        INNER JOIN RendezVous ON Factures.IdRendezVous = RendezVous.IdRendezVous
                        WHERE RendezVous.IdPatient = ?
                          AND Factures.StatutPaiement = 'Payé'
                        ORDER BY Factures.DateEmission DESC;", conn))
                    {
                        cmd.Parameters.AddWithValue("?", SessionPatient.IdPatient);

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

        private void ChargerFacturesImpayées()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                        SELECT 
                            Factures.IdFacture,
                            Factures.Montant,
                            Factures.StatutPaiement,
                            Factures.DateEmission
                        FROM Factures
                        INNER JOIN RendezVous ON Factures.IdRendezVous = RendezVous.IdRendezVous
                        WHERE RendezVous.IdPatient = ?
                          AND Factures.StatutPaiement = 'Impayé'
                        ORDER BY Factures.DateEmission DESC;", conn))
                    {
                        cmd.Parameters.AddWithValue("?", SessionPatient.IdPatient);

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

        private void button1_Click(object sender, EventArgs e)
        {
            // Vérifie si une facture est sélectionnée dans dataGridView2 (impayées)
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une facture impayée.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérifie si un mode de paiement est sélectionné
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un mode de paiement.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idFactureObj = dataGridView2.CurrentRow.Cells["IdFacture"].Value;

            if (idFactureObj == null || idFactureObj == DBNull.Value)
            {
                MessageBox.Show("Sélection invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(idFactureObj.ToString(), out int idFacture))
            {
                MessageBox.Show("ID de facture invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();

                    // D'abord, mettre à jour la facture comme payée
                    using (var cmdUpdate = new OleDbCommand("UPDATE Factures SET StatutPaiement = 'Payé' WHERE IdFacture = ?", conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("?", idFacture);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // Ensuite, insérer dans la table Paiements
                    using (var cmdInsert = new OleDbCommand(@"
                INSERT INTO Paiements (IdFacture, MontantPaye, ModePaiement)
                VALUES (?, ?, ?);", conn))
                    {
                        // Tu peux récupérer le montant payé directement depuis le DataGridView
                        decimal montantPaye = 0;
                        var montantObj = dataGridView2.CurrentRow.Cells["Montant"].Value;
                        if (montantObj != null && decimal.TryParse(montantObj.ToString(), out decimal m))
                        {
                            montantPaye = m;
                        }
                        else
                        {
                            MessageBox.Show("Montant invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        cmdInsert.Parameters.AddWithValue("?", idFacture);
                        cmdInsert.Parameters.AddWithValue("?", montantPaye);
                        cmdInsert.Parameters.AddWithValue("?", comboBox1.SelectedItem.ToString());

                        cmdInsert.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Facture payée et paiement enregistré avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recharger les grilles après la mise à jour
                ChargerFacturesPayées();
                ChargerFacturesImpayées();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour du statut de la facture ou de l'enregistrement du paiement :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
