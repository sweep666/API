using Newtonsoft.Json;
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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }
        private void btn_toevoeg_Click(object sender, EventArgs e)
        {
            User user = new User
            {
                userFirstname = txtbx_voornaam.Text,
                userLastname = txtbx_achternaam.Text,
                userEmail = txtbx_email.Text,
                userUsername = txtbx_gebruikersnaam.Text,
                userPassword = textBoxWachtwoord.Text
            };

            user.register();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login f = new Login();
            f.Show();
            this.Hide();

        }
    }
}
