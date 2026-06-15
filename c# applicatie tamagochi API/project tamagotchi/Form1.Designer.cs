namespace project_tamagotchi
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.pbLevenpbLeven = new System.Windows.Forms.ProgressBar();
            this.pbDorst = new System.Windows.Forms.ProgressBar();
            this.pbHonger = new System.Windows.Forms.ProgressBar();
            this.btnDrinken = new System.Windows.Forms.Button();
            this.btnEten = new System.Windows.Forms.Button();
            this.lblLeven = new System.Windows.Forms.Label();
            this.lblHonger = new System.Windows.Forms.Label();
            this.lblDorst = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblScoreGetal = new System.Windows.Forms.Label();
            this.tmrLeven = new System.Windows.Forms.Timer(this.components);
            this.tmrHonger = new System.Windows.Forms.Timer(this.components);
            this.tmrDorst = new System.Windows.Forms.Timer(this.components);
            this.pbxAang = new System.Windows.Forms.PictureBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbxAang)).BeginInit();
            this.SuspendLayout();
            // 
            // pbLevenpbLeven
            // 
            this.pbLevenpbLeven.Location = new System.Drawing.Point(130, 49);
            this.pbLevenpbLeven.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pbLevenpbLeven.Name = "pbLevenpbLeven";
            this.pbLevenpbLeven.Size = new System.Drawing.Size(336, 24);
            this.pbLevenpbLeven.TabIndex = 0;
            this.pbLevenpbLeven.Value = 100;
            this.pbLevenpbLeven.Click += new System.EventHandler(this.pbLevenpbLeven_Click);
            // 
            // pbDorst
            // 
            this.pbDorst.Location = new System.Drawing.Point(9, 161);
            this.pbDorst.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pbDorst.Name = "pbDorst";
            this.pbDorst.Size = new System.Drawing.Size(134, 28);
            this.pbDorst.TabIndex = 1;
            this.pbDorst.Value = 100;
            // 
            // pbHonger
            // 
            this.pbHonger.BackColor = System.Drawing.SystemColors.Control;
            this.pbHonger.Location = new System.Drawing.Point(458, 161);
            this.pbHonger.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pbHonger.Name = "pbHonger";
            this.pbHonger.Size = new System.Drawing.Size(134, 28);
            this.pbHonger.TabIndex = 2;
            this.pbHonger.Value = 100;
            // 
            // btnDrinken
            // 
            this.btnDrinken.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnDrinken.Location = new System.Drawing.Point(9, 206);
            this.btnDrinken.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDrinken.Name = "btnDrinken";
            this.btnDrinken.Size = new System.Drawing.Size(134, 30);
            this.btnDrinken.TabIndex = 3;
            this.btnDrinken.Text = "Geef drinken";
            this.btnDrinken.UseVisualStyleBackColor = false;
            this.btnDrinken.Click += new System.EventHandler(this.btnDrinken_Click);
            // 
            // btnEten
            // 
            this.btnEten.BackColor = System.Drawing.Color.Lime;
            this.btnEten.Location = new System.Drawing.Point(458, 206);
            this.btnEten.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEten.Name = "btnEten";
            this.btnEten.Size = new System.Drawing.Size(134, 30);
            this.btnEten.TabIndex = 4;
            this.btnEten.Text = "Geef eten";
            this.btnEten.UseVisualStyleBackColor = false;
            this.btnEten.Click += new System.EventHandler(this.btnEten_Click);
            // 
            // lblLeven
            // 
            this.lblLeven.AutoSize = true;
            this.lblLeven.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeven.Location = new System.Drawing.Point(269, 17);
            this.lblLeven.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLeven.Name = "lblLeven";
            this.lblLeven.Size = new System.Drawing.Size(74, 30);
            this.lblLeven.TabIndex = 6;
            this.lblLeven.Text = "Leven";
            // 
            // lblHonger
            // 
            this.lblHonger.AutoSize = true;
            this.lblHonger.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHonger.Location = new System.Drawing.Point(482, 121);
            this.lblHonger.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHonger.Name = "lblHonger";
            this.lblHonger.Size = new System.Drawing.Size(92, 30);
            this.lblHonger.TabIndex = 7;
            this.lblHonger.Text = "Honger";
            // 
            // lblDorst
            // 
            this.lblDorst.AutoSize = true;
            this.lblDorst.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDorst.Location = new System.Drawing.Point(43, 121);
            this.lblDorst.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDorst.Name = "lblDorst";
            this.lblDorst.Size = new System.Drawing.Size(70, 30);
            this.lblDorst.TabIndex = 8;
            this.lblDorst.Text = "Dorst";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.Location = new System.Drawing.Point(223, 98);
            this.lblScore.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(76, 30);
            this.lblScore.TabIndex = 9;
            this.lblScore.Text = "Score:";
            // 
            // lblScoreGetal
            // 
            this.lblScoreGetal.AutoSize = true;
            this.lblScoreGetal.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScoreGetal.Location = new System.Drawing.Point(308, 98);
            this.lblScoreGetal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblScoreGetal.Name = "lblScoreGetal";
            this.lblScoreGetal.Size = new System.Drawing.Size(0, 30);
            this.lblScoreGetal.TabIndex = 10;
            // 
            // tmrLeven
            // 
            this.tmrLeven.Interval = 500;
            this.tmrLeven.Tick += new System.EventHandler(this.tmrLeven_Tick);
            // 
            // tmrHonger
            // 
            this.tmrHonger.Interval = 500;
            this.tmrHonger.Tick += new System.EventHandler(this.tmrHonger_Tick);
            // 
            // tmrDorst
            // 
            this.tmrDorst.Interval = 500;
            this.tmrDorst.Tick += new System.EventHandler(this.tmrDorst_Tick);
            // 
            // pbxAang
            // 
            this.pbxAang.Image = global::project_tamagotchi.Properties.Resources.happy_aang;
            this.pbxAang.Location = new System.Drawing.Point(227, 161);
            this.pbxAang.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pbxAang.Name = "pbxAang";
            this.pbxAang.Size = new System.Drawing.Size(151, 176);
            this.pbxAang.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxAang.TabIndex = 5;
            this.pbxAang.TabStop = false;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(635, 21);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(129, 316);
            this.listBox1.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(788, 366);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.lblScoreGetal);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblDorst);
            this.Controls.Add(this.lblHonger);
            this.Controls.Add(this.lblLeven);
            this.Controls.Add(this.pbxAang);
            this.Controls.Add(this.btnEten);
            this.Controls.Add(this.btnDrinken);
            this.Controls.Add(this.pbHonger);
            this.Controls.Add(this.pbDorst);
            this.Controls.Add(this.pbLevenpbLeven);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxAang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar pbLevenpbLeven;
        private System.Windows.Forms.ProgressBar pbDorst;
        private System.Windows.Forms.ProgressBar pbHonger;
        private System.Windows.Forms.Button btnDrinken;
        private System.Windows.Forms.Button btnEten;
        private System.Windows.Forms.PictureBox pbxAang;
        private System.Windows.Forms.Label lblLeven;
        private System.Windows.Forms.Label lblHonger;
        private System.Windows.Forms.Label lblDorst;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblScoreGetal;
        private System.Windows.Forms.Timer tmrLeven;
        private System.Windows.Forms.Timer tmrHonger;
        private System.Windows.Forms.Timer tmrDorst;
        private System.Windows.Forms.ListBox listBox1;
    }
}

