namespace GUI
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.Insert_panel = new System.Windows.Forms.Panel();
            this.textBox_hegyseg = new System.Windows.Forms.TextBox();
            this.textBox_orszag = new System.Windows.Forms.TextBox();
            this.textBox_magassag = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button_Hozzaad = new System.Windows.Forms.Button();
            this.button_torles = new System.Windows.Forms.Button();
            this.button_meresek_megnyitasa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.Insert_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(600, 347);
            this.dataGridView1.TabIndex = 0;
            // 
            // textBox_name
            // 
            this.textBox_name.Location = new System.Drawing.Point(162, 3);
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.Size = new System.Drawing.Size(158, 20);
            this.textBox_name.TabIndex = 1;
            this.textBox_name.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Insert_panel
            // 
            this.Insert_panel.Controls.Add(this.button_meresek_megnyitasa);
            this.Insert_panel.Controls.Add(this.button_torles);
            this.Insert_panel.Controls.Add(this.button_Hozzaad);
            this.Insert_panel.Controls.Add(this.comboBox1);
            this.Insert_panel.Controls.Add(this.textBox_magassag);
            this.Insert_panel.Controls.Add(this.textBox_orszag);
            this.Insert_panel.Controls.Add(this.textBox_hegyseg);
            this.Insert_panel.Controls.Add(this.textBox_name);
            this.Insert_panel.Location = new System.Drawing.Point(12, 377);
            this.Insert_panel.Name = "Insert_panel";
            this.Insert_panel.Size = new System.Drawing.Size(323, 262);
            this.Insert_panel.TabIndex = 2;
            // 
            // textBox_hegyseg
            // 
            this.textBox_hegyseg.Location = new System.Drawing.Point(162, 29);
            this.textBox_hegyseg.Name = "textBox_hegyseg";
            this.textBox_hegyseg.Size = new System.Drawing.Size(158, 20);
            this.textBox_hegyseg.TabIndex = 2;
            // 
            // textBox_orszag
            // 
            this.textBox_orszag.Location = new System.Drawing.Point(162, 55);
            this.textBox_orszag.Name = "textBox_orszag";
            this.textBox_orszag.Size = new System.Drawing.Size(158, 20);
            this.textBox_orszag.TabIndex = 3;
            // 
            // textBox_magassag
            // 
            this.textBox_magassag.Location = new System.Drawing.Point(162, 81);
            this.textBox_magassag.Name = "textBox_magassag";
            this.textBox_magassag.Size = new System.Drawing.Size(158, 20);
            this.textBox_magassag.TabIndex = 4;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(162, 107);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(158, 21);
            this.comboBox1.TabIndex = 5;
            // 
            // button_Hozzaad
            // 
            this.button_Hozzaad.Location = new System.Drawing.Point(3, 214);
            this.button_Hozzaad.Name = "button_Hozzaad";
            this.button_Hozzaad.Size = new System.Drawing.Size(94, 45);
            this.button_Hozzaad.TabIndex = 6;
            this.button_Hozzaad.Text = "Hozzáad";
            this.button_Hozzaad.UseVisualStyleBackColor = true;
            this.button_Hozzaad.Click += new System.EventHandler(this.button_Hozzaad_Click);
            // 
            // button_torles
            // 
            this.button_torles.Location = new System.Drawing.Point(114, 214);
            this.button_torles.Name = "button_torles";
            this.button_torles.Size = new System.Drawing.Size(94, 45);
            this.button_torles.TabIndex = 7;
            this.button_torles.Text = "Törlés";
            this.button_torles.UseVisualStyleBackColor = true;
            // 
            // button_meresek_megnyitasa
            // 
            this.button_meresek_megnyitasa.Location = new System.Drawing.Point(226, 214);
            this.button_meresek_megnyitasa.Name = "button_meresek_megnyitasa";
            this.button_meresek_megnyitasa.Size = new System.Drawing.Size(94, 45);
            this.button_meresek_megnyitasa.TabIndex = 8;
            this.button_meresek_megnyitasa.Text = "Meresek Megnyitása";
            this.button_meresek_megnyitasa.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 651);
            this.Controls.Add(this.Insert_panel);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.Insert_panel.ResumeLayout(false);
            this.Insert_panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.Panel Insert_panel;
        private System.Windows.Forms.Button button_Hozzaad;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox_magassag;
        private System.Windows.Forms.TextBox textBox_orszag;
        private System.Windows.Forms.TextBox textBox_hegyseg;
        private System.Windows.Forms.Button button_meresek_megnyitasa;
        private System.Windows.Forms.Button button_torles;
    }
}

