using System;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu.Forms
{
    public partial class AnaForm : Form
    {
        private int kullaniciID;
        private string rol;

        public AnaForm(int kullaniciID, string kullaniciRol)
        {
            InitializeComponent();

            this.kullaniciID = kullaniciID;
            this.rol = kullaniciRol;
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            MusteriForm form = new MusteriForm();
            form.Show();
        }

        private void btnAraclar_Click(object sender, EventArgs e)
        {
            AracForm frm = new AracForm(rol);
            frm.Show();
        }

        private void btnRezervasyon_Click(object sender, EventArgs e)
        {
            RezervasyonForm form = new RezervasyonForm();
            form.Show();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            RaporForm form = new RaporForm();
            form.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}