using AracKiralamaOtomasyonu.Context;
using AracKiralamaOtomasyonu.Interfaces;
using AracKiralamaOtomasyonu.Managers;
using AracKiralamaOtomasyonu.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class RezervasyonForm : Form
    {
        IRezervasyonService rezervasyonService = new RezervasyonManager();

        AracKiralamaContext db = new AracKiralamaContext();
        public RezervasyonForm()
        {
            InitializeComponent();
        }

        private void RezervasyonForm_Load(object sender, EventArgs e)
        {
            ComboboxlariYenile();
        }

        private void ComboboxlariYenile()
        {
            var musteriler = db.Musteriler.ToList().Select(m => new
            {
                MusteriID = m.MusteriID,
                AdSoyad = (m.Ad + " " + m.Soyad).Trim()
            }).ToList();

            cmbMusteri.DataSource = musteriler;
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "MusteriID";

            var araclar = db.Araclar.ToList()
                .Where(x => x.Durum != null && x.Durum.Trim().ToLower() == "müsait")
                .Select(a => new
                {
                    AracID = a.AracID,
                    AracBilgi = a.Marka + " " + a.Model + " (" + a.Plaka + ")"
                }).ToList();

            cmbArac.DataSource = araclar;
            cmbArac.DisplayMember = "AracBilgi";
            cmbArac.ValueMember = "AracID";
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (cmbArac.SelectedValue == null)
            {
                MessageBox.Show("Lütfen hesaplama yapmak için bir araç seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = (dtTeslim.Value.Date - dtAlis.Value.Date).Days;
            if (gun <= 0) gun = 1; // Aynı gün teslimse en az 1 günlük sayılsın

            int aracID = Convert.ToInt32(cmbArac.SelectedValue);
            var arac = db.Araclar.Find(aracID);

            if (arac == null)
            {
                MessageBox.Show("Seçilen araç veri tabanında bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal toplam = gun * arac.GunlukUcret;
            txtToplam.Text = toplam.ToString();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null || cmbArac.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri ve araç seçtiğinizden emin olun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtToplam.Text, out decimal toplamTutar))
            {
                MessageBox.Show("Lütfen önce hesapla butonuna basarak tutarı hesaplayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenAracID = Convert.ToInt32(cmbArac.SelectedValue);

            // Veritabanından son durumu kontrol edelim (Başkası kiralamış olabilir)
            var secilenArac = db.Araclar.Find(secilenAracID);
            if (secilenArac == null || secilenArac.Durum.Trim().ToLower() != "müsait")
            {
                MessageBox.Show("Seçilen araç artık müsait değil. Başka biri tarafından kiralanmış olabilir.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ComboboxlariYenile(); // Listeyi güncelleyelim
                return;
            }

            Rezervasyonlar r = new Rezervasyonlar
            {
                MusteriID = Convert.ToInt32(cmbMusteri.SelectedValue),
                AracID = secilenAracID,
                AlisTarihi = dtAlis.Value,
                TeslimTarihi = dtTeslim.Value,
                ToplamTutar = toplamTutar
            };

            rezervasyonService.Ekle(r);

            MessageBox.Show("Rezervasyon oluşturuldu ✔");
            ListeyiYenile();
            ComboboxlariYenile(); // Kiralanan aracı combobox'tan düşürmek için
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            var liste = db.Rezervasyonlar.Select(x => new
            {
                RezervasyonID = x.RezervasyonID,
                AracMarka = x.Araclar.Marka,
                AracModel = x.Araclar.Model,
                AracPlaka = x.Araclar.Plaka,
                MusteriAdSoyad = x.Musteriler.Ad + " " + x.Musteriler.Soyad,
                AlisTarihi = x.AlisTarihi,
                TeslimTarihi = x.TeslimTarihi
            }).ToList().Select(x => new
            {
                RezervasyonID = x.RezervasyonID,
                AracMarka = x.AracMarka,
                AracModel = x.AracModel,
                AracPlaka = x.AracPlaka,
                MusteriAdSoyad = x.MusteriAdSoyad,
                Gun = (x.TeslimTarihi.Date - x.AlisTarihi.Date).Days <= 0 ? 1 : (x.TeslimTarihi.Date - x.AlisTarihi.Date).Days,
                AlisTarihi = x.AlisTarihi,
                TeslimTarihi = x.TeslimTarihi
            }).ToList();

            dataGridView1.DataSource = liste;

            if (dataGridView1.Columns["RezervasyonID"] != null)
                dataGridView1.Columns["RezervasyonID"].Visible = false;

            if (dataGridView1.Columns["AracMarka"] != null)
                dataGridView1.Columns["AracMarka"].HeaderText = "Araç Marka";

            if (dataGridView1.Columns["AracModel"] != null)
                dataGridView1.Columns["AracModel"].HeaderText = "Araç Model";

            if (dataGridView1.Columns["AracPlaka"] != null)
                dataGridView1.Columns["AracPlaka"].HeaderText = "Araç Plaka";

            if (dataGridView1.Columns["MusteriAdSoyad"] != null)
                dataGridView1.Columns["MusteriAdSoyad"].HeaderText = "Müşteri Ad Soyad";

            if (dataGridView1.Columns["Gun"] != null)
                dataGridView1.Columns["Gun"].HeaderText = "Gün";

            if (dataGridView1.Columns["AlisTarihi"] != null)
                dataGridView1.Columns["AlisTarihi"].HeaderText = "Alış Tarihi";

            if (dataGridView1.Columns["TeslimTarihi"] != null)
                dataGridView1.Columns["TeslimTarihi"].HeaderText = "Teslim Tarihi";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RezervasyonID"].Value);

            rezervasyonService.Sil(id);

            MessageBox.Show("Rezervasyon silindi ✔");

            ListeyiYenile();
            ComboboxlariYenile();
        }
    }
}
