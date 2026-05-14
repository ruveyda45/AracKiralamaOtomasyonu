using System;
using System.Linq;
using System.Windows.Forms;
using AracKiralamaOtomasyonu.Context;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnSifreGoster_Click(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !txtSifre.UseSystemPasswordChar;

            btnSifreGoster.Text = txtSifre.UseSystemPasswordChar
                ? "Göster"
                : "Gizle";
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KayitForm kayitForm = new KayitForm();
            kayitForm.Show();
            this.Hide();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            using (AracKiralamaContext db = new AracKiralamaContext())
            {
                string kullaniciAdi = txtKullaniciAdi.Text.Trim();
                string sifre = txtSifre.Text.Trim();

                if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
                {
                    MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz");
                    return;
                }

                var kullanici = db.Kullanicilar
                    .FirstOrDefault(x =>
                        x.KullaniciAdi == kullaniciAdi &&
                        x.Sifre == sifre);

                // ❗ kullanıcı kontrolü EKLENMİŞ HALİ
                if (kullanici != null)
                {
                    MessageBox.Show("Giriş başarılı ✔");

                    if (kullanici.Rol == "Admin")
                    {
                        AnaForm ana = new AnaForm(kullanici.KullaniciID, "Admin");
                        ana.Show();
                    }
                    else
                    {
                        AnaForm ana = new AnaForm(kullanici.KullaniciID, "User");
                        ana.Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı ❌");
                }
            }
        }
    }
}