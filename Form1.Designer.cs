namespace VérnyomásnaplóFG
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Systemmsg = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            Meds = new CheckBox();
            szisztoles = new Label();
            diasztoles = new Label();
            pulse = new Label();
            save = new Button();
            log = new Button();
            Daynight = new ComboBox();
            New = new Button();
            Report = new Button();
            SuspendLayout();
            // 
            // Systemmsg
            // 
            Systemmsg.AutoSize = true;
            Systemmsg.Location = new Point(37, 113);
            Systemmsg.Name = "Systemmsg";
            Systemmsg.Size = new Size(128, 20);
            Systemmsg.TabIndex = 9;
            Systemmsg.Text = "Rendszerüzenetek";
            Systemmsg.Click += Systemmsg_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(11, 388);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(175, 388);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(323, 391);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(474, 392);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 3;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // Meds
            // 
            Meds.AutoSize = true;
            Meds.Location = new Point(610, 340);
            Meds.Name = "Meds";
            Meds.Size = new Size(99, 24);
            Meds.TabIndex = 5;
            Meds.Text = "Gyógyszer";
            Meds.UseVisualStyleBackColor = true;
            Meds.CheckedChanged += Meds_CheckedChanged;
            // 
            // szisztoles
            // 
            szisztoles.AutoSize = true;
            szisztoles.Location = new Point(21, 339);
            szisztoles.Name = "szisztoles";
            szisztoles.Size = new Size(113, 20);
            szisztoles.TabIndex = 6;
            szisztoles.Text = "Szisztolés érték:";
            szisztoles.Click += szisztoles_Click;
            // 
            // diasztoles
            // 
            diasztoles.AutoSize = true;
            diasztoles.Location = new Point(181, 336);
            diasztoles.Name = "diasztoles";
            diasztoles.Size = new Size(117, 20);
            diasztoles.TabIndex = 7;
            diasztoles.Text = "Diasztolés érték:";
            diasztoles.Click += diasztoles_Click;
            // 
            // pulse
            // 
            pulse.AutoSize = true;
            pulse.Location = new Point(334, 340);
            pulse.Name = "pulse";
            pulse.Size = new Size(53, 20);
            pulse.TabIndex = 8;
            pulse.Text = "Pulzus:";
            pulse.Click += pulse_Click;
            // 
            // save
            // 
            save.Location = new Point(37, 221);
            save.Name = "save";
            save.Size = new Size(127, 45);
            save.TabIndex = 10;
            save.Text = "Mentés";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // log
            // 
            log.Location = new Point(589, 221);
            log.Name = "log";
            log.Size = new Size(135, 45);
            log.TabIndex = 11;
            log.Text = "Log";
            log.UseVisualStyleBackColor = true;
            log.Click += log_Click;
            // 
            // Daynight
            // 
            Daynight.DropDownStyle = ComboBoxStyle.DropDownList;
            Daynight.FormattingEnabled = true;
            Daynight.Items.AddRange(new object[] { "Nappal", "Éjszaka" });
            Daynight.Location = new Point(435, 336);
            Daynight.Name = "Daynight";
            Daynight.Size = new Size(151, 28);
            Daynight.TabIndex = 12;
            Daynight.SelectedIndexChanged += Daynight_SelectedIndexChanged;
            // 
            // New
            // 
            New.Location = new Point(35, 285);
            New.Margin = new Padding(3, 4, 3, 4);
            New.Name = "New";
            New.Size = new Size(86, 31);
            New.TabIndex = 13;
            New.Text = "Új adat";
            New.UseVisualStyleBackColor = true;
            New.Click += New_Click;
            // 
            // Report
            // 
            Report.Enabled = false;
            Report.Location = new Point(582, 81);
            Report.Name = "Report";
            Report.Size = new Size(127, 52);
            Report.TabIndex = 14;
            Report.Text = "Jelentés";
            Report.UseVisualStyleBackColor = true;
            Report.Click += Report_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = Properties.Resources.images;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(800, 451);
            Controls.Add(Report);
            Controls.Add(New);
            Controls.Add(Daynight);
            Controls.Add(log);
            Controls.Add(save);
            Controls.Add(Systemmsg);
            Controls.Add(pulse);
            Controls.Add(diasztoles);
            Controls.Add(szisztoles);
            Controls.Add(Meds);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private DateTimePicker dateTimePicker1;
        private CheckBox Meds;
        private Label szisztoles;
        private Label diasztoles;
        private Label pulse;
        private Button save;
        private Button log;
        private ComboBox Daynight;
        public Label Systemmsg;
        private Button New;
        private Button Report;
    }
}
