using System;
using System.Collections.Generic;
using System.Text;

namespace InLesson9
{
    class Hayvan
    {
        public string Tur { get; set; }
        public string Isim { get; set; }
        public string SesYolu { get; set; }

        public void Sescikar()
        {
            MessageBox.Show("Hayvan sesi çıkarıyor.");
        }
    }
}
