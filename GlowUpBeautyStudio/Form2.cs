using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GlowUpBeautyStudio
{
    public partial class Form2 : Form
    {
        // Tek Boyutlu Dizi (Array) Tanımlama
        // Güzellik merkezinde sunulan hizmetleri bir dizi içinde saklıyoruz
        string[] hizmetler = { "Cilt Bakımı (Klasik)", "Medikal Makyaj", "Lazer Epilasyon", "İpek Kirpik", "GlowUp Özel Bakım" };

        public Form2()
        {
            InitializeComponent();
        }
        // Form2 açıldığı anda çalışacak kodlar

        private void Form2_Load(object sender, EventArgs e)
        {
            // Döngü Kullanımı
            // Yukarıdaki dizide yer alan tüm hizmetleri foreach döngüsü ile ComboBox listesine aktarıyoruz
            foreach (string hizmet in hizmetler)
            {
                comboBox1.Items.Add(hizmet);
            }
            comboBox1.SelectedIndex = 0;// Listenin ilk elemanını otomatik seçili getir
        }
        // Tekrardan Kaçınma / Kendi Yazdığımız Metot (Fonksiyon)
        // Seçilen hizmetin adına göre fiyat belirleyen, kod kalabalığını önleyen metodumuz
        private int FiyatHesapla(string secilenHizmet)
        {
            if (secilenHizmet == "GlowUp Özel Bakım")
            {
                return 1500;
            }
            else if (secilenHizmet == "Cilt Bakımı (Klasik)")
            {
                return 600;
            }
            else
            {
                return 850;
            }
        }
        // Temizleme metodu
        private void Temizle()
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = 0;
        }
        // Randevuyu Onayla Butonuna tıklandığında çalışacak kodlar
        private void button1_Click(object sender, EventArgs e)
        {
            //Hata Kontrolü ve Güvenlik(Try-Catch)
            if (textBox1.Text == "")
            {
                MessageBox.Show("Telefon numarası boş bırakılamaz!");
                return;
            }
            // Telefon numarası uzunluk kontrolü
            if (textBox1.Text.Length != 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır!");
                return;
            }

            try
            {
                // Eğer textBox1 içindeki veri sayıya çevrilemezse kod direkt catch bloğuna atlar
                long telefonNo = Convert.ToInt64(textBox1.Text);
                //Rastgelelik Faktörü(Random Sınıfı)
                Random rastgele = new Random();
                int randevuKodu = rastgele.Next(1000, 9999);
                // Kendi yazdığımız fiyat hesaplama metodunu çağırıyoruz
                int toplamUcret = FiyatHesapla(comboBox1.SelectedItem.ToString());
                // Elde ettiğimiz tüm verileri ListBox içine düzenli bir şekilde yazdırıyoruz
                listBox1.Items.Clear();
                listBox1.Items.Add("=== GLOWUP BEAUTY STUDIO ===");
                listBox1.Items.Add("Müşteri Telefon: " + telefonNo);
                listBox1.Items.Add("Seçilen İşlem: " + comboBox1.SelectedItem.ToString());
                listBox1.Items.Add("Toplam Tutar: " + toplamUcret + " TL");
                listBox1.Items.Add("Randevu Takip Kodu: #" + randevuKodu);
                listBox1.Items.Add("================================");
                //Zaman Faktörü(Timer &ProgressBar)
                progressBar1.Value = 0;
                timer1.Interval = 50; // Timer'ın tetiklenme hızı (milisaniye)
                timer1.Start(); // Zamanlayıcıyı başlatıyoruz
            }
            catch (Exception)
            {
                // Programın çökmesi engellendi ve kullanıcıya uyarı mesajı gösterildi
                MessageBox.Show("Lütfen telefon numarası alanına harf girmeyiniz, sadece sayı giriniz!", "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
              }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 5;
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Randevunuz sisteme başarıyla kaydedildi!", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
