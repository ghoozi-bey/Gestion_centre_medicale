using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class voir_dossier : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";

        public voir_dossier()
        {
            InitializeComponent();
            ChargerDocuments();
        }

        private void ChargerDocuments()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();

                    int idDossier = -1;
                    using (var cmdDossier = new OleDbCommand("SELECT IdDossier FROM DossiersMedicaux WHERE IdPatient = ?", conn))
                    {
                        cmdDossier.Parameters.AddWithValue("?", SessionPatient.IdPatient);
                        var result = cmdDossier.ExecuteScalar();
                        if (result != null)
                            idDossier = Convert.ToInt32(result);
                    }

                    if (idDossier == -1)
                    {
                        MessageBox.Show("Aucun dossier médical trouvé.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    using (var cmd = new OleDbCommand(@"
                        SELECT 
                            IdDocument,
                            TypeDocument AS [Type de Document],
                            DateAjout AS [Date d'Ajout]
                        FROM DocumentsMedicaux
                        WHERE IdDossier = ?
                        ORDER BY DateAjout DESC;", conn))
                    {
                        cmd.Parameters.AddWithValue("?", idDossier);

                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        dataGridView1.DataSource = dt;

                        if (dataGridView1.Columns.Contains("IdDocument"))
                        {
                            dataGridView1.Columns["IdDocument"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement du dossier médical :\n{ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un document à ouvrir.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object idDocObj = dataGridView1.SelectedRows[0].Cells["IdDocument"].Value;
            if (idDocObj == null || idDocObj == DBNull.Value)
            {
                MessageBox.Show("Document introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(idDocObj.ToString(), out int idDocument))
            {
                MessageBox.Show("ID document invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();

                    string sql = "SELECT Fichier FROM DocumentsMedicaux WHERE IdDocument = ?";
                    using (var cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", idDocument);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader["Fichier"] == DBNull.Value)
                                {
                                    MessageBox.Show("Aucun fichier attaché.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                // 📢 Ici on lit comme string :
                                string fichierPath = reader["Fichier"].ToString();

                                if (!System.IO.File.Exists(fichierPath))
                                {
                                    MessageBox.Show("Fichier introuvable sur le disque.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                // Ouvrir le fichier existant
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                                {
                                    FileName = fichierPath,
                                    UseShellExecute = true
                                });
                            }
                            else
                            {
                                MessageBox.Show("Document non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Impossible d'ouvrir le document :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            espace_patient espacePatient = new espace_patient();
            espacePatient.Show();
            this.Hide();
        }
    }
}
