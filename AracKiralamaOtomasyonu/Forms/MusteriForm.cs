using System;
using System.Windows.Forms;
using AracKiralamaOtomasyonu.Interfaces;
using AracKiralamaOtomasyonu.Managers;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class MusteriForm : Form
    {
        IMusteriService musteriService = new MusteriManager();

        public MusteriForm()
        {
            InitializeComponent();
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        // 🔥 LISTELE METODU EKSİKTİ
        private void Listele()
        {
            dataGridView1.DataSource = musteriService.Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Musteriler m = new Musteriler
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                TcNo = txtTc.Text,
                Telefon = txtTelefon.Text,
                EhliyetNo = txtEhliyetNo.Text,
                Adres = txtAdres.Text
            };

            musteriService.Ekle(m);

            MessageBox.Show("Eklendi ✔");

            Listele(); // 🔥 GRID GÜNCELLE
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kayıt seçiniz!");
                return;
            }

            Musteriler m = new Musteriler
            {
                MusteriID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MusteriID"].Value),
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                TcNo = txtTc.Text,
                Telefon = txtTelefon.Text,
                EhliyetNo = txtEhliyetNo.Text,
                Adres = txtAdres.Text
            };

            musteriService.Guncelle(m);

            MessageBox.Show("Güncellendi ✔");

            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir müşteri seçin");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MusteriID"].Value);

            bool sonuc = musteriService.Sil(id); // 🔥 HATA BURADAYDI

            if (sonuc)
            {
                MessageBox.Show("Kayıt silindi ✔");
                Listele(); // 🔥 GRID YENİLE
            }
            else
            {
                MessageBox.Show("Kayıt bulunamadı ❌");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            txtAd.Text = dataGridView1.CurrentRow.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = dataGridView1.CurrentRow.Cells["Soyad"].Value?.ToString();
            txtTc.Text = dataGridView1.CurrentRow.Cells["TcNo"].Value?.ToString();
            txtTelefon.Text = dataGridView1.CurrentRow.Cells["Telefon"].Value?.ToString();
            txtEhliyetNo.Text = dataGridView1.CurrentRow.Cells["EhliyetNo"].Value?.ToString();
            txtAdres.Text = dataGridView1.CurrentRow.Cells["Adres"].Value?.ToString();
        }
    }
}