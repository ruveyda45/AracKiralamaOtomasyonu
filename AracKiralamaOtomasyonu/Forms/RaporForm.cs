using System;
using AracKiralamaOtomasyonu.Context;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class RaporForm : Form
    {
        AracKiralamaContext db = new AracKiralamaContext();
        public RaporForm()
        {
            InitializeComponent();
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            // sutüğn eşitlemek için
            dataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.DataSource = db.Araclar.ToList();
        }

        private void btnArac_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Araclar.ToList();
        }

        private void btnRezervasyon_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Rezervasyonlar.ToList();
        }

        private void btnOzet_Click(object sender, EventArgs e)
        {
            int aracSayisi = db.Araclar.Count();

            int rezervasyonSayisi = db.Rezervasyonlar.Count();

            decimal toplamKazanc = db.Rezervasyonlar.Sum(x => (decimal?)x.ToplamTutar) ?? 0;

            lblArac.Text = "Araç: " + aracSayisi;
            lblRez.Text = "Rezervasyon: " + rezervasyonSayisi;
            lblKazanc.Text = "Kazanç: " + toplamKazanc + " TL";
        }
    }
}
