using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GlowUpBeautyStudio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Kullanıcı adı "admin" ve şifre "3435" ise giriş başarılı sayılacak
            if (textBox1.Text == "admin" && textBox2.Text == "1234")
            {
                MessageBox.Show("GlowUp Studio Yönetim Paneline Hoş Geldiniz!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Çoklu Form Mantığı(Show / Hide geçişi)
                Form2 randevuEkrani = new Form2();
                randevuEkrani.Show();// İkinci formu ekrana getirir
                this.Hide(); // İlk formu (giriş ekranını) gizler
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
              
        }
    }
}
