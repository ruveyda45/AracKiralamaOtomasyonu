using System;
using System.Linq;
using System.Windows.Forms;
using AracKiralamaOtomasyonu.Context;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class KayitForm : Form
    {
        public KayitForm()
        {
            InitializeComponent();
        }

        AracKiralamaContext db = new AracKiralamaContext();

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text == "" ||
                txtKullaniciAdi.Text == "" ||
                txtSifre.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldur");
                return;
            }

            // 🔥 Aynı kullanıcı adı var mı kontrol
            var varMi = db.Kullanicilar
                .FirstOrDefault(x => x.KullaniciAdi == txtKullaniciAdi.Text);

            if (varMi != null)
            {
                MessageBox.Show("Bu kullanıcı adı zaten var!");
                return;
            }

            Kullanicilar yeni = new Kullanicilar
            {
                AdSoyad = txtAdSoyad.Text,
                KullaniciAdi = txtKullaniciAdi.Text,
                Sifre = txtSifre.Text,
                Rol = "User"
            };

            db.Kullanicilar.Add(yeni);
            db.SaveChanges();

            MessageBox.Show("Kayıt başarılı ✔");

            this.Close();
        }
    }
}