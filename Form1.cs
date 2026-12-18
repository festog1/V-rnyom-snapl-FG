namespace VérnyomásnaplóFG
{
    using System.Diagnostics;
    using System.IO;
    using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Systemmsg_Click(object sender, EventArgs e)
        {
            //test
            Process.Start("notepad.exe", "logvalues");
            Process.Start("notepad.exe", "report");
            //test
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (Daynight.SelectedItem == null || textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                Systemmsg.Text = "Nincs meg minden kötelező információ!";
            }
            else
            {
                bool isSzisztolesValid = int.TryParse(textBox1.Text, out int szisztolesValue);
                bool isDiasztolesValid = int.TryParse(textBox2.Text, out int diasztolesValue);
                bool isPulseValid = int.TryParse(textBox3.Text, out int pulseValue);
                bool aremedstaken = false;
                if (Meds.CheckState == CheckState.Checked)
                {
                    aremedstaken = true;
                }
                string medsvalasz = "";
                if (aremedstaken)
                {
                    medsvalasz = "vett be gyógyszereket";
                }
                else
                {
                    medsvalasz = "nem vett be gyógyszereket";
                }
                if (!isSzisztolesValid || !isDiasztolesValid || !isPulseValid)
                {
                    Systemmsg.Text = "A vérnyomás és a pulzus csak szám lehet!";
                }
                else
                {
                    Systemmsg.Text = "Sikeres adatmegadás";
                    File.AppendAllText("measures.txt", $"A mérés ideje: {dateTimePicker1.Value},{Daynight.SelectedItem}, a vérnyomás: {szisztolesValue}/{diasztolesValue} és a pulzus: {pulseValue}, és {medsvalasz}.");
                    File.AppendAllText("measures.txt", "\n");
                    File.AppendAllText("logvalues.txt", $"{dateTimePicker1.Value};{Daynight.SelectedItem};{szisztolesValue};{diasztolesValue};{pulseValue};{aremedstaken} \n");
                    save.Enabled = false;
                    save.BackColor = Color.Beige;
                    Report.Enabled = true;
                    Report.BackColor = Color.DarkOliveGreen;
                }
            }

        }

        private void log_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe", "measures.txt");
        }

        private void szisztoles_Click(object sender, EventArgs e)
        {

        }

        private void diasztoles_Click(object sender, EventArgs e)
        {

        }

        private void pulse_Click(object sender, EventArgs e)
        {

        }

        private void Daynight_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Meds_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            BackColor = Color.Beige;
            textBox1.BackColor = Color.BurlyWood;
            textBox2.BackColor = Color.BurlyWood;
            textBox3.BackColor = Color.BurlyWood;
            Daynight.BackColor = Color.Chocolate;
            log.BackColor = Color.DarkOliveGreen;
            save.BackColor = Color.DarkOliveGreen;
            Report.BackColor = Color.Beige;
            Systemmsg.BackColor = Color.BurlyWood;
            New.BackColor = Color.BurlyWood;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //szisz

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //disz
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //puls
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void New_Click(object sender, EventArgs e)
        {
            Meds.CheckState = CheckState.Indeterminate;
            Daynight.SelectedItem = null;
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            save.Enabled = true;
            save.BackColor = Color.DarkOliveGreen;
            Report.Enabled = false;
            Report.BackColor = Color.Beige;
        }

        static List<Elozomeresek> meresek = new List<Elozomeresek>();
        private void Report_Click(object sender, EventArgs e)
        {
            
            StreamReader sr = new StreamReader("logvalues.txt");
            if (meresek.Count == 0)
            {
                while (!sr.EndOfStream)
                {
                    meresek.Add(new Elozomeresek(sr.ReadLine()));
                }
                
            }
            else
            {
                string last = "";
                while (!sr.EndOfStream)
                { 
                    last = sr.ReadLine();
                }
                meresek.Add(new Elozomeresek(last));
            }
            sr.Close();
            Report.BackColor= Color.Beige;
            Report.Enabled = false;
            List <int> sises = [];
            List <int> dises = [];
            List <int> pulses = [];
            for (int i = 0; i < meresek.Count; i++) 
            {
                string num = meresek[i].sis;
                sises.Add(int.Parse(num));
                num = meresek[i].dis;
                dises.Add(int.Parse(num));
                num = meresek[i].pulse;
                pulses.Add(int.Parse(num));
            }
            int avgs = 0;
            int avgd = 0;
            int avgp = 0;
            for (int i = 0; i < meresek.Count; i++)
            {
                avgs += sises[i];
                avgd += dises[i];
                avgp += pulses[i];
            }
            avgs /= sises.Count;
            avgd /= sises.Count;
            avgp /= sises.Count;
            File.AppendAllText("report.txt",$"Az átlagos vérnyomás {avgs}/{avgd} és a pulzus {avgp}");
            File.AppendAllText("report.txt", "\n");
            if (meresek.Count >= 7) 
            {
                List<int> heti = new List<int>();
                for (int i = 0; i < meresek.Count/7; i++)
                {
                    int weeks = 0;
                    int weekd = 0;
                    int weekp = 0;
                    for (int j = 0; j < 7; j++)
                    {
                        weeks += sises[(i*7)+j];
                        weekd += dises[(i * 7) + j];
                        weekp += pulses[(i * 7) + j];
                    }
                    weeks /= 7;
                    weekd /= 7;
                    weekp /= 7;
                    heti.Add(weeks);
                    heti.Add(weekd);
                    heti.Add(weekp);
                }
                for (int i = 0; i < heti.Count/3; i++)
                {
                    File.AppendAllText("report.txt", $"A {i}. heti átlag: {heti[(i*3) + 0]}/{heti[(i * 3) + 1]} @ {heti[(i * 3) + 2]}");
                    File.AppendAllText("report.txt","\n");
                }
            }
        }
    }
}
