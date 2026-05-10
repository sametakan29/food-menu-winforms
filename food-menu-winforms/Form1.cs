using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace YemekMenusuUygulamasi
{
    public partial class Form1 : Form
    {
        private Yiyecek s;
        private Menu m;

        public Form1()
        {
            InitializeComponent();
            m = new Menu();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ComboBox'a veri türleri ekleniyor
            comboBox1.Items.Add("Meyve");
            comboBox1.Items.Add("Salata");
            comboBox1.Items.Add("Tatlı");
            comboBox1.Items.Add("İçecek");
            comboBox1.SelectedIndex = 0;

            // Label'ların textleri ayarlanıyor
            label1.Text = "Adı:";
            label2.Text = "Cinsi:";
            label3.Text = "Fiyat:";
            label4.Text = "KDV Oranı:";
            label5.Text = "Kalori:";
            label6.Text = "Yiyecek Türü:";
            label7.Text = "Menü:";

            // Buton metinleri
            button1.Text = "Ekle";
            button2.Text = "Sil";
            button3.Text = "Menüyü Kontrol Et";

            // Form başlığı
            this.Text = "Yemek Menüsü Uygulaması";
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = textBox1.Text;
                string cins = textBox2.Text;
                double fiyat = Convert.ToDouble(textBox3.Text);
                double kdvOrani = Convert.ToDouble(textBox4.Text);
                double kalori = Convert.ToDouble(textBox5.Text);

                switch (comboBox1.SelectedItem.ToString())
                {
                    case "Meyve":
                        s = new Meyve(ad, cins, fiyat, kdvOrani, kalori);
                        break;
                    case "Salata":
                        s = new Salata(ad, cins, fiyat, kdvOrani, kalori);
                        break;
                    case "Tatlı":
                        s = new Tatli(ad, cins, fiyat, kdvOrani, kalori);
                        break;
                    case "İçecek":
                        s = new Icecek(ad, cins, fiyat, kdvOrani, kalori);
                        break;
                }

                m.Ekle(s);

                // ListBox'u güncelle
                boş.Items.Clear();
                foreach (var item in m.MenuYazdir())
                {
                    boş.Items.Add(item.Yazdir());
                }

                // TextBox'ları temizle
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();

                // Toplam bilgiler
                label8.Text = "Toplam Fiyat: " + m.ToplamFiyat() + " TL";
                label9.Text = "Toplam Kalori: " + m.ToplamKalori() + " kcal";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (boş.SelectedIndex >= 0)
            {
                m.Sil(boş.SelectedIndex);

                // ListBox'u güncelle
                boş.Items.Clear();
                foreach (var item in m.MenuYazdir())
                {
                    boş.Items.Add(item.Yazdir());
                }

                // Toplam bilgiler
                label8.Text = "Toplam Fiyat: " + m.ToplamFiyat() + " TL";
                label9.Text = "Toplam Kalori: " + m.ToplamKalori() + " kcal";
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            double toplamFiyat = m.ToplamFiyat();
            double toplamKalori = m.ToplamKalori();

            // Burada fiyat ve kalori aralıklarını belirleyebilirsiniz
            double minFiyat = 50;
            double maxFiyat = 500;
            double minKalori = 500;
            double maxKalori = 2500;

            if (toplamFiyat >= minFiyat && toplamFiyat <= maxFiyat &&
                toplamKalori >= minKalori && toplamKalori <= maxKalori)
            {
                MessageBox.Show("Menü kabul edildi!\n\n" +
                                "Toplam Fiyat: " + toplamFiyat + " TL\n" +
                                "Toplam Kalori: " + toplamKalori + " kcal",
                                "Menü Onaylandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Menü kabul edilmedi!\n\n" +
                                "Fiyat aralığı: " + minFiyat + "-" + maxFiyat + " TL\n" +
                                "Kalori aralığı: " + minKalori + "-" + maxKalori + " kcal\n\n" +
                                "Sizin menünüz:\n" +
                                "Toplam Fiyat: " + toplamFiyat + " TL\n" +
                                "Toplam Kalori: " + toplamKalori + " kcal",
                                "Menü Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }

    // Temel Yiyecek sınıfı
    public class Yiyecek
    {
        public string adi;
        public string cins;
        public double fiyat;
        public double kdvOrani;

        public Yiyecek() // Varsayılan kurucu
        {
            adi = "";
            cins = "";
            fiyat = 0;
            kdvOrani = 0;
        }

        public Yiyecek(string a, string c, double f, double kdv) // Parametreli kurucu
        {
            adi = a;
            cins = c;
            fiyat = f;
            kdvOrani = kdv;
        }

        public virtual string Yazdir()
        {
            String data = String.Format("{0,-10} {1,-10} {2,10} {3,3} ",
                adi, cins, fiyat, kdvOrani);
            return data;
        }
    }

    // Meyve sınıfı - Yiyecek sınıfından türetilmiştir
    public class Meyve : Yiyecek
    {
        public double kalori;

        public Meyve() : base()
        {
            kalori = 0;
        }

        public Meyve(string a, string c, double f, double kdv, double k) : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string Yazdir()
        {
            String data = String.Format("{0,-10} {1,-10} {2,10} {3,3} {4,5} (Meyve)",
                adi, cins, fiyat, kdvOrani, kalori);
            return data;
        }
    }

    // Salata sınıfı - Yiyecek sınıfından türetilmiştir
    public class Salata : Yiyecek
    {
        public double kalori;

        public Salata() : base()
        {
            kalori = 0;
        }

        public Salata(string a, string c, double f, double kdv, double k) : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string Yazdir()
        {
            String data = String.Format("{0,-10} {1,-10} {2,10} {3,3} {4,5} (Salata)",
                adi, cins, fiyat, kdvOrani, kalori);
            return data;
        }
    }

    // Tatlı sınıfı - Yiyecek sınıfından türetilmiştir
    public class Tatli : Yiyecek
    {
        public double kalori;

        public Tatli() : base()
        {
            kalori = 0;
        }

        public Tatli(string a, string c, double f, double kdv, double k) : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string Yazdir()
        {
            String data = String.Format("{0,-10} {1,-10} {2,10} {3,3} {4,5} (Tatlı)",
                adi, cins, fiyat, kdvOrani, kalori);
            return data;
        }
    }

    // İçecek sınıfı - Yiyecek sınıfından türetilmiştir
    public class Icecek : Yiyecek
    {
        public double kalori;

        public Icecek() : base()
        {
            kalori = 0;
        }

        public Icecek(string a, string c, double f, double kdv, double k) : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string Yazdir()
        {
            String data = String.Format("{0,-10} {1,-10} {2,10} {3,3} {4,5} (İçecek)",
                adi, cins, fiyat, kdvOrani, kalori);
            return data;
        }
    }

    // Menu sınıfı - Liste tutar
    public class Menu
    {
        private List<Yiyecek> liste;

        public Menu()
        {
            liste = new List<Yiyecek>();
        }

        public void Ekle(Yiyecek y)
        {
            liste.Add(y);
        }

        public void Sil(int indeks)
        {
            if (indeks >= 0 && indeks < liste.Count)
            {
                liste.RemoveAt(indeks);
            }
        }

        public List<Yiyecek> MenuYazdir()
        {
            return liste;
        }

        public double ToplamFiyat()
        {
            double toplam = 0;
            foreach (var item in liste)
            {
                toplam += item.fiyat;
            }
            return toplam;
        }

        public double ToplamKalori()
        {
            double toplam = 0;
            foreach (var item in liste)
            {
                if (item is Meyve meyve)
                    toplam += meyve.kalori;
                else if (item is Salata salata)
                    toplam += salata.kalori;
                else if (item is Tatli tatli)
                    toplam += tatli.kalori;
                else if (item is Icecek icecek)
                    toplam += icecek.kalori;
            }
            return toplam;
        }
    }
}