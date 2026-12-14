using System;
using System.Collections.Generic;
using System.Text;

namespace InLesson9
{
    abstract class TasimaAraci
    {
        public  int kapasite;
        public string guzerhah;
        public double ucret;
        public string tur;

        void UcretTahsil()
        {

            MessageBox.Show("Ücret tahsil edildi.");
        }

        void YolcuAl()
        {
            MessageBox.Show("Yolcu alındı.");
        }

    }

    class Metro : TasimaAraci
    {
        public Metro(int kapasite, string guzerhah, double ucret)
        {
            this.kapasite = kapasite;
            this.guzerhah = guzerhah;
            this.ucret = ucret;
            tur = "Metro";

        }

        void UcretTahsil() { 
        
            MessageBox.Show("Metro ücreti tahsil edildi.");
        }

        void YolcuAl()
        {

            MessageBox.Show("Metro yolcusu alındı.");
        }
    }

    class Otobus : TasimaAraci
    {
        public Otobus(int kapasite, string guzerhah, double ucret)
        {
            this.kapasite = kapasite;
            this.guzerhah = guzerhah;
            this.ucret = ucret;
            tur = "Otobüs";
        }
        void UcretTahsil()
        {

            MessageBox.Show("Otobüs ücreti tahsil edildi.");
        }
        void YolcuAl()
        {
            MessageBox.Show("Otobüs yolcusu alındı.");
        }
    }
}
