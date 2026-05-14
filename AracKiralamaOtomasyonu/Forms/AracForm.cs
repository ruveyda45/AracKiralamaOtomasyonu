using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class AracForm : Form
    {
        string rol;
        IAracService aracService = new AracManager();

        public AracForm()
        {
            InitializeComponent();
        }
        public AracForm(string kullaniciRol)
        {
            InitializeComponent();

            rol = kullaniciRol;
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtYil.Text, out int yil))
            {
                MessageBox.Show("Lütfen geçerli bir yıl giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtUcret.Text, out decimal ucret))
            {
                if (!decimal.TryParse(txtFiyat.Text, out ucret))
                {
                    MessageBox.Show("Lütfen geçerli bir ücret giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            Araclar a = new Araclar
            {
                Marka = txtMarka.Text,
                Model = txtModel.Text,
                Plaka = txtPlaka.Text,
                Yil = yil,
                Renk = txtRenk.Text,
                VitesTipi = cmbVites.Text,
                YakitTipi = cmbYakit.Text,
                GunlukUcret = ucret
            };

            aracService.Ekle(a);

            MessageBox.Show("Araç eklendi ✔");
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = aracService.Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            if (!int.TryParse(txtYil.Text, out int yil))
            {
                MessageBox.Show("Lütfen geçerli bir yıl giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtUcret.Text, out decimal ucret))
            {
                if (!decimal.TryParse(txtFiyat.Text, out ucret))
                {
                    MessageBox.Show("Lütfen geçerli bir ücret giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            Araclar a = new Araclar
            {
                AracID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AracID"].Value),
                Marka = txtMarka.Text,
                Model = txtModel.Text,
                Plaka = txtPlaka.Text,
                Yil = yil,
                Renk = txtRenk.Text,
                VitesTipi = cmbVites.Text,
                YakitTipi = cmbYakit.Text,
                GunlukUcret = ucret
            };

            aracService.Guncelle(a);

            MessageBox.Show("Güncellendi ✔");

            dataGridView1.DataSource = aracService.Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AracID"].Value);

            aracService.Sil(id);

            MessageBox.Show("Silindi ✔");

            dataGridView1.DataSource = aracService.Listele();

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            txtMarka.Text = dataGridView1.CurrentRow.Cells["Marka"].Value?.ToString();
            txtModel.Text = dataGridView1.CurrentRow.Cells["Model"].Value?.ToString();
            txtPlaka.Text = dataGridView1.CurrentRow.Cells["Plaka"].Value?.ToString();
            txtYil.Text = dataGridView1.CurrentRow.Cells["Yil"].Value?.ToString();
            txtRenk.Text = dataGridView1.CurrentRow.Cells["Renk"].Value?.ToString();
            cmbVites.Text = dataGridView1.CurrentRow.Cells["VitesTipi"].Value?.ToString();
            cmbYakit.Text = dataGridView1.CurrentRow.Cells["YakitTipi"].Value?.ToString();
            txtUcret.Text = dataGridView1.CurrentRow.Cells["GunlukUcret"].Value?.ToString();
        }

        private void AracForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Rol: " + rol);

            if (rol.ToLower() == "user")
            {
                btnEkle.Visible = false;
                btnGuncelle.Visible = false;
                btnSil.Visible = false;
            }
        }
    }
}
