using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Windows.Forms;

namespace gestion_centre_medicale
{
    public partial class prendre_rendezvous : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        private List<DateTime> _datesDisponibles = new List<DateTime>();
        private DateTime _derniereDateValide = DateTime.Today;
        private bool _chargementMedecins = false;

        public prendre_rendezvous()
        {
            InitializeComponent();

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            monthCalendar1.DateChanged += monthCalendar1_DateChanged;

            ChargerSpecialites();
        }

        private void ChargerSpecialites()
        {
            comboBox1.Items.Clear();
            using (var conn = new OleDbConnection(_cs))
            using (var cmd = new OleDbCommand("SELECT DISTINCT [Specialite] FROM [Medecins];", conn))
            {
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                        comboBox1.Items.Add(rdr["Specialite"].ToString());
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;
            ChargerMedecinsParSpecialite(comboBox1.SelectedItem.ToString());
        }

        private void ChargerMedecinsParSpecialite(string specialite)
        {
            var liste = new List<KeyValuePair<int, string>>();
            _chargementMedecins = true;

            using (var conn = new OleDbConnection(_cs))
            using (var cmd = new OleDbCommand(@"
                SELECT M.IdMedecin, U.Nom, U.Prenom
                FROM Medecins AS M
                INNER JOIN Utilisateurs AS U ON M.IdUtilisateur = U.IdUtilisateur
                WHERE M.Specialite = ?;", conn))
            {
                cmd.Parameters.AddWithValue("?", specialite);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        int id = Convert.ToInt32(rdr["IdMedecin"]);
                        string nom = rdr["Nom"].ToString();
                        string prenom = rdr["Prenom"].ToString();
                        liste.Add(new KeyValuePair<int, string>(id, $"Dr. {nom} {prenom}"));
                    }
                }
            }

            comboBox2.DataSource = null;
            comboBox2.Items.Clear();
            comboBox3.Items.Clear();

            if (liste.Count == 0)
            {
                MessageBox.Show($"Aucun médecin trouvé pour « {specialite} ».", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _chargementMedecins = false;
                return;
            }

            comboBox2.DataSource = liste;
            comboBox2.DisplayMember = "Value";
            comboBox2.ValueMember = "Key";
            comboBox2.SelectedIndex = -1;

            _chargementMedecins = false;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementMedecins) return;
            if (comboBox2.SelectedIndex < 0) return;
            int idMed = ((KeyValuePair<int, string>)comboBox2.SelectedItem).Key;
            ChercherProchaineDisponibilite(idMed);
        }

        private void ChercherProchaineDisponibilite(int idMedecin)
        {
            _datesDisponibles.Clear();
            DateTime dateTest = DateTime.Today;
            DateTime limite = dateTest.AddDays(30);

            using (var conn = new OleDbConnection(_cs))
            {
                conn.Open();
                while (dateTest <= limite)
                {
                    using (var cmd = new OleDbCommand(@"
                        SELECT COUNT(*) FROM dispoMedecin
                        WHERE IdMedecin = ? AND jr_semaine = ?", conn))
                    {
                        cmd.Parameters.AddWithValue("?", idMedecin);
                        cmd.Parameters.AddWithValue("?", dateTest);

                        int c = Convert.ToInt32(cmd.ExecuteScalar());
                        if (c > 0)
                            _datesDisponibles.Add(dateTest);
                    }
                    dateTest = dateTest.AddDays(1);
                }
            }

            if (_datesDisponibles.Count == 0)
            {
                MessageBox.Show("Ce médecin n'a aucune disponibilité ce mois-ci.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comboBox3.Items.Clear();
                monthCalendar1.BoldedDates = Array.Empty<DateTime>();
                return;
            }

            monthCalendar1.BoldedDates = _datesDisponibles.ToArray();
            monthCalendar1.MinDate = _datesDisponibles[0];
            monthCalendar1.MaxDate = _datesDisponibles[_datesDisponibles.Count - 1];

            _derniereDateValide = _datesDisponibles[0];
            monthCalendar1.SetDate(_derniereDateValide);
            FiltrerDisponibilites(idMedecin, _derniereDateValide);
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (comboBox1.SelectedIndex < 0 || comboBox2.SelectedIndex < 0)
            {
                monthCalendar1.DateChanged -= monthCalendar1_DateChanged;
                monthCalendar1.SetDate(_derniereDateValide);
                monthCalendar1.DateChanged += monthCalendar1_DateChanged;

                MessageBox.Show("Veuillez d'abord sélectionner une spécialité et un médecin.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idMed = ((KeyValuePair<int, string>)comboBox2.SelectedItem).Key;
            DateTime dateChoisie = e.Start.Date;

            if (_datesDisponibles.Contains(dateChoisie))
            {
                _derniereDateValide = dateChoisie;
                FiltrerDisponibilites(idMed, dateChoisie);
            }
            else
            {
                monthCalendar1.DateChanged -= monthCalendar1_DateChanged;
                monthCalendar1.SetDate(_derniereDateValide);
                monthCalendar1.DateChanged += monthCalendar1_DateChanged;
                MessageBox.Show("Date non disponible. Choisissez une date en gras.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FiltrerDisponibilites(int idMedecin, DateTime dateChoisie)
        {
            comboBox3.Items.Clear();
            using (var conn = new OleDbConnection(_cs))
            using (var cmd = new OleDbCommand(@"
                SELECT heur_deb, heur_fin
                FROM dispoMedecin
                WHERE IdMedecin = ? AND jr_semaine = ?", conn))
            {
                cmd.Parameters.AddWithValue("?", idMedecin);
                cmd.Parameters.AddWithValue("?", dateChoisie);

                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        DateTime debut = Convert.ToDateTime(rdr["heur_deb"]);
                        DateTime fin = Convert.ToDateTime(rdr["heur_fin"]);
                        RemplirComboBoxHeures(debut, fin, idMedecin, dateChoisie);
                    }
                }
            }
        }

        private void RemplirComboBoxHeures(DateTime debut, DateTime fin, int idMedecin, DateTime dateChoisie)
        {
            DateTime current = new DateTime(dateChoisie.Year, dateChoisie.Month, dateChoisie.Day, debut.Hour, debut.Minute, 0);
            DateTime end = new DateTime(dateChoisie.Year, dateChoisie.Month, dateChoisie.Day, fin.Hour, fin.Minute, 0);

            while (current < end)
            {
                comboBox3.Items.Add(current.ToString("HH:mm"));
                current = current.AddMinutes(30);
            }

            SupprimerHeuresPrises(idMedecin, dateChoisie);
        }

        private void SupprimerHeuresPrises(int idMedecin, DateTime dateChoisie)
        {
            var heuresPrises = new HashSet<string>();
            using (var conn = new OleDbConnection(_cs))
            using (var cmd = new OleDbCommand(@"
                SELECT DateRendezVous
                FROM RendezVous
                WHERE IdMedecin = ? AND DateValue(DateRendezVous) = ?", conn))
            {
                cmd.Parameters.AddWithValue("?", idMedecin);
                cmd.Parameters.AddWithValue("?", dateChoisie.Date);

                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                        heuresPrises.Add(Convert.ToDateTime(rdr["DateRendezVous"]).ToString("HH:mm"));
                }
            }

            var toRemove = new List<object>();
            foreach (var item in comboBox3.Items)
            {
                if (item is string s && heuresPrises.Contains(s))
                    toRemove.Add(item);
            }

            foreach (var item in toRemove)
                comboBox3.Items.Remove(item);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex < 0 || comboBox3.SelectedIndex < 0)
            {
                MessageBox.Show("Sélectionnez un médecin et une heure.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idMed = ((KeyValuePair<int, string>)comboBox2.SelectedItem).Key;
            DateTime date = monthCalendar1.SelectionStart.Date;
            TimeSpan heure = TimeSpan.Parse(comboBox3.SelectedItem.ToString());
            DateTime dateHeure = date.Add(heure);
            int idPatient = SessionPatient.IdPatient;

            using (var conn = new OleDbConnection(_cs))
            using (var cmd = new OleDbCommand(@"
                INSERT INTO RendezVous (IdPatient, IdMedecin, DateRendezVous, Statut, Notes)
                VALUES (?, ?, ?, ?, ?);", conn))
            {
                cmd.Parameters.AddWithValue("?", idPatient);
                cmd.Parameters.AddWithValue("?", idMed);
                cmd.Parameters.AddWithValue("?", dateHeure);
                cmd.Parameters.AddWithValue("?", "Réservé");
                cmd.Parameters.AddWithValue("?", "");

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Rendez-vous réservé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            new espace_patient().Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            espace_patient espacePatient = new espace_patient();
            espacePatient.Show();
            this.Hide();
        }
    }
}
