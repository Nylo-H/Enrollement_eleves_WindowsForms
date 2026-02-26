using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestBunifi.BLL;
using TestBunifi.DAL;


namespace TestBunifi
{
    public partial class DashBoardControl : UserControl
    {
        private readonly StatsBLL statsBLL = new StatsBLL();
        public DashBoardControl()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
        }


        private void LoadInscriptionPie()
        {
            var (inscrits, nonInscrits) = statsBLL.GetInscriptionStats();

            chartInscription.Datasets.Clear();

            var dataset = new Guna.Charts.WinForms.GunaPieDataset
            {
                Label = "Inscriptions"
            };

            dataset.DataPoints.Add("Inscrits", inscrits);
            dataset.DataPoints.Add("Non inscrits", nonInscrits);

            chartInscription.Datasets.Add(dataset);
            chartInscription.Update();
        }   

        private void DashBoardControl_Load(object sender, EventArgs e)
        {
            LoadInscriptionPie();
            LoadBarEffectifs();
            LoadCounters();

            chartEffectifs.Title.Text = "Effectif des élèves par classe";
           // chartEffectifs.Title.Font = new Font("Segoe UI", 11, FontStyle.Bold);
           chartInscription.Title.Text = "Statistiques d'inscription";

            chartEffectifs.Legend.Display = true;
            chartEffectifs.Legend.Position = Guna.Charts.WinForms.LegendPosition.Top;
        }


        private void LoadBarEffectifs()
        {
            var stats = statsBLL.GetEffectifParClasse();

            chartEffectifs.Datasets.Clear();

            var dataset = new Guna.Charts.WinForms.GunaBarDataset
            {
                Label = "Effectif par classe"
            };

            foreach (var s in stats)
            {
                dataset.DataPoints.Add(s.Classe, s.Effectif);
            }

            chartEffectifs.Datasets.Add(dataset);
            chartEffectifs.Update();
        }

        private void LoadCounters()
        {
            int totalEleves = statsBLL.GetTotalEleves();
            int totalUsers = statsBLL.GetTotalUsers();

            btnTotalEleve.Text = "Nombre total d'élève enrôlé \n" + totalEleves.ToString();
            btnTotalUsers.Text = "Nombre total d'utilisateur \n" + totalUsers.ToString();
        }


    }
}
