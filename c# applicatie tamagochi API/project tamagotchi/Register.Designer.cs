namespace project_tamagotchi
{
    partial class Register
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxWachtwoord = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtbx_email = new System.Windows.Forms.TextBox();
            this.txtbx_gebruikersnaam = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_toevoeg = new System.Windows.Forms.Button();
            this.txtbx_achternaam = new System.Windows.Forms.TextBox();
            this.txtbx_voornaam = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxWachtwoord
            // 
            this.textBoxWachtwoord.Location = new System.Drawing.Point(404, 249);
            this.textBoxWachtwoord.Name = "textBoxWachtwoord";
            this.textBoxWachtwoord.Size = new System.Drawing.Size(100, 20);
            this.textBoxWachtwoord.TabIndex = 25;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(298, 249);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "wachtwoord";
            // 
            // txtbx_email
            // 
            this.txtbx_email.Location = new System.Drawing.Point(404, 197);
            this.txtbx_email.Name = "txtbx_email";
            this.txtbx_email.Size = new System.Drawing.Size(100, 20);
            this.txtbx_email.TabIndex = 23;
            // 
            // txtbx_gebruikersnaam
            // 
            this.txtbx_gebruikersnaam.Location = new System.Drawing.Point(404, 223);
            this.txtbx_gebruikersnaam.Name = "txtbx_gebruikersnaam";
            this.txtbx_gebruikersnaam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_gebruikersnaam.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(298, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(32, 13);
            this.label6.TabIndex = 21;
            this.label6.Text = "Email";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(298, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Gebruikersnaam";
            // 
            // btn_toevoeg
            // 
            this.btn_toevoeg.Location = new System.Drawing.Point(301, 284);
            this.btn_toevoeg.Name = "btn_toevoeg";
            this.btn_toevoeg.Size = new System.Drawing.Size(203, 27);
            this.btn_toevoeg.TabIndex = 19;
            this.btn_toevoeg.Text = "Toevoegen";
            this.btn_toevoeg.UseVisualStyleBackColor = true;
            this.btn_toevoeg.Click += new System.EventHandler(this.btn_toevoeg_Click);
            // 
            // txtbx_achternaam
            // 
            this.txtbx_achternaam.Location = new System.Drawing.Point(404, 170);
            this.txtbx_achternaam.Name = "txtbx_achternaam";
            this.txtbx_achternaam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_achternaam.TabIndex = 18;
            // 
            // txtbx_voornaam
            // 
            this.txtbx_voornaam.Location = new System.Drawing.Point(404, 140);
            this.txtbx_voornaam.Name = "txtbx_voornaam";
            this.txtbx_voornaam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_voornaam.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(297, 170);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Achternaam";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(298, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Voornaam";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(71, 284);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 26;
            this.button1.Text = "terug";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxWachtwoord);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtbx_email);
            this.Controls.Add(this.txtbx_gebruikersnaam);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_toevoeg);
            this.Controls.Add(this.txtbx_achternaam);
            this.Controls.Add(this.txtbx_voornaam);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Name = "Register";
            this.Text = "Register";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxWachtwoord;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtbx_email;
        private System.Windows.Forms.TextBox txtbx_gebruikersnaam;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_toevoeg;
        private System.Windows.Forms.TextBox txtbx_achternaam;
        private System.Windows.Forms.TextBox txtbx_voornaam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
    }
}