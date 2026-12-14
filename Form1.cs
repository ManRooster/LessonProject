namespace InLesson9
{
    public partial class Form1 : Form
    {

        List<Metro> Metros = new List<Metro>();
        List<Otobus> Otobusler = new List<Otobus>();
        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.Add("Metro");
            comboBox1.Items.Add("Otobüs");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir taşıma aracı seçin.");
                return;
            }
            else if (comboBox1.SelectedItem.ToString() == "Metro")
            {
                Metro metro = new Metro(int.Parse(textBox1.Text), textBox3.Text, double.Parse(textBox2.Text));
                Metros.Add(metro);
            }
            else if (comboBox1.SelectedItem.ToString() == "Otobüs")
            {
                Otobus otobus = new Otobus(int.Parse(textBox1.Text), textBox3.Text, double.Parse(textBox2.Text));
                Otobusler.Add(otobus);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var metro in Metros)
            {
                listBox1.Items.Add($"Tür: {metro.tur}, Kapasite: {metro.kapasite}, Güzergah: {metro.guzerhah}, Ücret: {metro.ucret}");
            }
            foreach (var otobus in Otobusler)
            {
                listBox1.Items.Add($"Tür: {otobus.tur}, Kapasite: {otobus.kapasite}, Güzergah: {otobus.guzerhah}, Ücret: {otobus.ucret}");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }
    }
}
