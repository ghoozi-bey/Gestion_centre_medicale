using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class ajout_document : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        private string cheminFichier = "";

        public ajout_document()
        {
            InitializeComponent();
            try
            {
                ChargerPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur au chargement des patients :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerPatients()
        {
            using (var conn = new OleDbConnection(_cs))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT IdPatient, Nom & ' ' & Prenom AS NomComplet FROM Patients;", conn))
                {
                    var dt = new DataTable();
                    var adapter = new OleDbDataAdapter(cmd);
                    adapter.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "NomComplet";
                    comboBox1.ValueMember = "IdPatient";
                    comboBox1.SelectedIndex = -1;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        if (Path.GetExtension(ofd.FileName)?.ToLower() == ".pdf")
                        {
                            cheminFichier = ofd.FileName;
                        }
                        else
                        {
                            MessageBox.Show("Veuillez sélectionner un fichier PDF valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sélection du fichier :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex < 0 || string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(cheminFichier))
            {
                MessageBox.Show("Veuillez remplir toutes les informations.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();

                    // 1. Trouver IdDossier
                    int idDossier = -1;
                    using (var cmdDossier = new OleDbCommand("SELECT IdDossier FROM DossiersMedicaux WHERE IdPatient = ?", conn))
                    {
                        cmdDossier.Parameters.AddWithValue("?", comboBox1.SelectedValue);
                        var result = cmdDossier.ExecuteScalar();
                        if (result != null)
                            idDossier = Convert.ToInt32(result);
                    }

                    if (idDossier == -1)
                    {
                        MessageBox.Show("Aucun dossier trouvé pour ce patient.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 2. Insérer un document sans fichier
                    int idDocument = -1;
                    using (var cmdInsert = new OleDbCommand("INSERT INTO DocumentsMedicaux (IdDossier, TypeDocument) VALUES (?, ?)", conn))
                    {
                        cmdInsert.Parameters.AddWithValue("?", idDossier);
                        cmdInsert.Parameters.AddWithValue("?", textBox1.Text);
                        cmdInsert.ExecuteNonQuery();
                    }

                    // 3. Récupérer l'ID du document inséré
                    using (var cmdIdentity = new OleDbCommand("SELECT @@IDENTITY", conn))
                    {
                        var result = cmdIdentity.ExecuteScalar();
                        if (result != null)
                            idDocument = Convert.ToInt32(result);
                    }

                    if (idDocument == -1)
                    {
                        MessageBox.Show("Erreur lors de la récupération du document.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 4. Ajouter le fichier dans le champ Pièce Jointe
                    string requeteSelect = "SELECT Fichier FROM DocumentsMedicaux WHERE IdDocument = ?";
                    using (var cmdSelect = new OleDbCommand(requeteSelect, conn))
                    {
                        cmdSelect.Parameters.AddWithValue("?", idDocument);

                        using (var reader = cmdSelect.ExecuteReader(CommandBehavior.SequentialAccess))
                        {
                            if (reader.Read())
                            {
                                object attachmentField = reader["Fichier"];
                                if (attachmentField is DBNull)
                                {
                                    // On va insérer un fichier
                                    using (var rs = new OleDbCommand("SELECT * FROM DocumentsMedicaux WHERE IdDocument = ?", conn))
                                    {
                                        rs.Parameters.AddWithValue("?", idDocument);

                                        using (var adapter = new OleDbDataAdapter(rs))
                                        {
                                            var dt = new DataTable();
                                            adapter.Fill(dt);

                                            if (dt.Rows.Count > 0)
                                            {
                                                var row = dt.Rows[0];
                                                DataRowVersion version = DataRowVersion.Current;

                                                // ATTENTION ICI: Créer une nouvelle pièce jointe
                                                if (row["Fichier", version] == DBNull.Value)
                                                {
                                                    // Créer le tableau des fichiers
                                                    row["Fichier"] = File.ReadAllBytes(cheminFichier);

                                                    OleDbCommandBuilder builder = new OleDbCommandBuilder(adapter);
                                                    adapter.UpdateCommand = builder.GetUpdateCommand();
                                                    adapter.Update(dt);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    MessageBox.Show("Document ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Nettoyer
                    cheminFichier = "";
                    textBox1.Clear();
                    comboBox1.SelectedIndex = -1;
                    espace_medecin espace_Medecin = new espace_medecin();
                    espace_Medecin.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout du document :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            espace_medecin espace_Medecin = new espace_medecin();
            espace_Medecin.Show();
            this.Hide();
        }
    }
}
