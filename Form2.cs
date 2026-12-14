using System;
using System.Media;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InLesson9
{
    public partial class Form2 : Form
    {
        List<Hayvan> Hayvanlar = new List<Hayvan>();
        SoundPlayer oynatici = new SoundPlayer();
        public Form2()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Önce listeden hayvan seç.");
                return;
            }

            string sesYolu = Hayvanlar[listBox1.SelectedIndex].SesYolu;

            if (string.IsNullOrWhiteSpace(sesYolu))
            {
                MessageBox.Show("Bu hayvan için ses dosyası seçilmemiş.");
                return;
            }

            oynatici.SoundLocation = sesYolu;
            oynatici.Play();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "WAV Ses Dosyası|*.wav";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                label3.Text = openFileDialog1.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Önce hayvan türünü seç.");
                return;
            }

            Hayvanlar.Add(new Hayvan { Tur = comboBox1.SelectedItem.ToString(), Isim = textBox1.Text, SesYolu = label3.Text });

            listBox1.Items.Clear();
            foreach (var hayvan in Hayvanlar)
            {
                listBox1.Items.Add($"{hayvan.Tur}, {hayvan.Isim}, {hayvan.SesYolu}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
