using project_tamagotchi.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_tamagotchi
{
    public partial class Form1 : Form
    {
        // Variabelen aanmaken voor eten, drinken, leven en de score
        int _score = 0;
        int eten = 100;
        int drinken = 100;
        int leven = 100;
        public Form1()
        {
            InitializeComponent();
        }
        private ScoreApiService scoreApi = new ScoreApiService();
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Het starten van de timers voor de progressbars
                tmrHonger.Start();
                tmrDorst.Start();
                tmrLeven.Start();

                LoadTop10();
            }
            catch (System.Exception boodschap)
            {
                MessageBox.Show(boodschap.Message);
            }
        }

        private void LoadTop10()
        {
            var scores = ScoreApiService.GetTop10();
            listBox1.Items.Clear();

            foreach (var s in scores)
            {
                listBox1.Items.Add($"User {s.username} - Score: {s.value}");
            }
        }

        private void btnDrinken_Click(object sender, EventArgs e)
        {
            geefDrinken();
        }

        private void tmrLeven_Tick(object sender, EventArgs e)
        {
            try
            {
                // elke timer tick wordt het leven verlaagd met 5
                if (eten == 0 && drinken == 0)
                {
                    leven -= 25;
                    pbLevenpbLeven.Value = leven;
                }
                // de score wordt verhoogd met 1
                _score += 1;
                lblScoreGetal.Text = _score.ToString();
                // een afbeelding toevoegen op basis van het leven
                if (leven == 0)
                {
                    pbxAang.Image = Resources.dead_aang;
                    tmrLeven.Stop();

                    MessageBox.Show("De avatar is helaas overleden. Uw behaalde score is " + _score + ".");

                    scoreApi.SendScoreToApi(_score);

                    Application.Exit();
                }
                else if (leven >= 1 && leven < 25)
                {
                    pbxAang.Image = Resources.weak_aang;
                }
                else if (leven >= 25 && leven < 50)
                {
                    pbxAang.Image = Resources.Aang_unhappy;
                }
                else if (leven >= 50 && leven < 75)
                {
                    pbxAang.Image = Resources.normal_aang;
                }
                else if (leven >= 75)
                {
                    pbxAang.Image = Resources.happy_aang;
                }
            }
            catch (System.Exception boodschap)
            {
                MessageBox.Show(boodschap.Message);
            }
        }

        private void btnEten_Click(object sender, EventArgs e)
        {
            geefEten();
        }

        private void pbLevenpbLeven_Click(object sender, EventArgs e)
        {
            
        }

        private void tmrHonger_Tick(object sender, EventArgs e)
        {
            try
            {
                // elke timer tick wordt het eten verlaagd met 5
                eten -= 25;
                if (eten < 0)
                {
                    eten = 0;
                }

                pbHonger.Value = eten;
            }
            catch (System.Exception boodschap)
            {
                MessageBox.Show(boodschap.Message);
            }
        }

        private void tmrDorst_Tick(object sender, EventArgs e)
        {
            try
            {
                // elke timer tick wordt het drinken verlaagd met 5
                drinken -= 25;
                if (drinken < 0)
                {
                    drinken = 0;
                }
                pbDorst.Value = drinken;
            }
            catch (System.Exception boodschap)
            {
                MessageBox.Show(boodschap.Message);
            }
        } 
        public void geefEten()
        {
            try
            {
                // ervoor zorgen dat de honger van het object tussen de 0 en 100 blijft
                if (pbHonger.Value <= 100 && pbHonger.Value >= 0)
                {
                    // als de honger binnen de 0 en 100 zit dan wordt honger opgehoogd met 5
                    eten += 20;
                    if (eten > 100)
                    {
                        eten = 100;
                    }
                    pbHonger.Value = eten;
                }
            }
            catch (System.Exception boodschap)
            {
                MessageBox.Show(boodschap.Message);
            }
        }
        public void geefDrinken()
        {
            try
            {
                // ervoor zorgen dat de dorst van het object tussen de 0 en 100 blijft
                if (pbDorst.Value <= 100 && pbDorst.Value >= 0)
                {
                    // als de dorst binnen de 0 en 100 zit dan wordt drinken opgehoogd met 5
                    drinken += 20;
                    pbDorst.Value = drinken;
                }
                if (drinken > 100)
                {
                    drinken = 100;
                }
            }
            catch (System.Exception boodschap)
            {
                MessageBox.Show(boodschap.Message);
            }
        }
    }



}
