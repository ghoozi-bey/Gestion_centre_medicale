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
using System.Windows.Forms.DataVisualization.Charting;


namespace gestion_centre_medicale
{
    public partial class analyse_tendances : Form
    {
        private string _cs = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\youss\OneDrive\Документы\gestion_med.accdb;Persist Security Info=False;";
        public analyse_tendances()
        {
            InitializeComponent();
            ChargerGraphiqueConsultations();
        }

        private void ChargerGraphiqueConsultations()
        {
            try
            {
                using (var conn = new OleDbConnection(_cs))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(@"
                SELECT 
                    FORMAT([DateRendezVous], 'mm') AS Mois, 
                    COUNT(IdRendezVous) AS NombreConsultations
                FROM RendezVous
                WHERE Statut = 'Consulté'
                GROUP BY FORMAT([DateRendezVous], 'mm')
                ORDER BY FORMAT([DateRendezVous], 'mm');", conn))
                    {
                        var dt = new DataTable();
                        using (var adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        // Nettoyer le graphique
                        chart1.Series.Clear();
                        chart1.ChartAreas.Clear();
                        chart1.ChartAreas.Add(new ChartArea("MainArea"));

                        // Ajouter une série
                        Series serie = new Series("Consultations");
                        serie.ChartType = SeriesChartType.Column;
                        chart1.Series.Add(serie);

                        // Créer un dictionnaire pour stocker les résultats
                        Dictionary<int, int> consultationsParMois = new Dictionary<int, int>();

                        foreach (DataRow row in dt.Rows)
                        {
                            int mois = Convert.ToInt32(row["Mois"]);
                            int nbConsultations = Convert.ToInt32(row["NombreConsultations"]);
                            consultationsParMois[mois] = nbConsultations;
                        }

                        // Boucle sur tous les mois de 1 à 12
                        for (int mois = 1; mois <= 12; mois++)
                        {
                            int nbConsultations = consultationsParMois.ContainsKey(mois) ? consultationsParMois[mois] : 0;

                            // Ajouter avec nom du mois
                            string nomMois = MoisEnFrancais(mois);
                            serie.Points.AddXY(nomMois, nbConsultations);
                        }

                        chart1.Titles.Clear();
                        chart1.Titles.Add("Consultations par Mois");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement du graphique :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Fonction utilitaire pour convertir numéro de mois ➔ texte français
        private string MoisEnFrancais(int mois)
        {
            string[] moisFrancais = { "Jan", "Fév", "Mars", "Avril", "Mai", "Juin",
                              "Juil", "Août", "Sept", "Oct", "Nov", "Déc" };
            return moisFrancais[mois - 1];
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
