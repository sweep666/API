using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_tamagotchi
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Sessie sessie = new Sessie();

            bool success = sessie.Login(
                textBoxGebruikersnaam.Text,
                textBoxWachtwoord.Text
            );

            if (success)
            {
                MessageBox.Show("Login successful!");

                Form1 f = new Form1();
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Login failed!");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxGebruikersnaam_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxWachtwoord_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Register f = new Register();
            f.Show();
            this.Hide();
        }
    }
}
