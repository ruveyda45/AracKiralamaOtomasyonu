namespace AracKiralamaOtomasyonu.Forms
{
    partial class RaporForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnArac = new System.Windows.Forms.Button();
            this.btnRezervasyon = new System.Windows.Forms.Button();
            this.btnOzet = new System.Windows.Forms.Button();
            this.lblArac = new System.Windows.Forms.Label();
            this.lblRez = new System.Windows.Forms.Label();
            this.lblKazanc = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 122);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(937, 475);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnArac
            // 
            this.btnArac.Location = new System.Drawing.Point(25, 25);
            this.btnArac.Name = "btnArac";
            this.btnArac.Size = new System.Drawing.Size(270, 39);
            this.btnArac.TabIndex = 1;
            this.btnArac.Text = "ARAÇ RAPORU";
            this.btnArac.UseVisualStyleBackColor = true;
            this.btnArac.Click += new System.EventHandler(this.btnArac_Click);
            // 
            // btnRezervasyon
            // 
            this.btnRezervasyon.Location = new System.Drawing.Point(313, 25);
            this.btnRezervasyon.Name = "btnRezervasyon";
            this.btnRezervasyon.Size = new System.Drawing.Size(270, 39);
            this.btnRezervasyon.TabIndex = 2;
            this.btnRezervasyon.Text = "REZERVASYON";
            this.btnRezervasyon.UseVisualStyleBackColor = true;
            this.btnRezervasyon.Click += new System.EventHandler(this.btnRezervasyon_Click);
            // 
            // btnOzet
            // 
            this.btnOzet.Location = new System.Drawing.Point(604, 25);
            this.btnOzet.Name = "btnOzet";
            this.btnOzet.Size = new System.Drawing.Size(270, 39);
            this.btnOzet.TabIndex = 3;
            this.btnOzet.Text = "ÖZET";
            this.btnOzet.UseVisualStyleBackColor = true;
            this.btnOzet.Click += new System.EventHandler(this.btnOzet_Click);
            // 
            // lblArac
            // 
            this.lblArac.AutoSize = true;
            this.lblArac.Location = new System.Drawing.Point(288, 90);
            this.lblArac.Name = "lblArac";
            this.lblArac.Size = new System.Drawing.Size(57, 16);
            this.lblArac.TabIndex = 4;
            this.lblArac.Text = "ARAÇ: 0";
            // 
            // lblRez
            // 
            this.lblRez.AutoSize = true;
            this.lblRez.Location = new System.Drawing.Point(371, 90);
            this.lblRez.Name = "lblRez";
            this.lblRez.Size = new System.Drawing.Size(119, 16);
            this.lblRez.TabIndex = 5;
            this.lblRez.Text = "REZERVASYON:0";
            // 
            // lblKazanc
            // 
            this.lblKazanc.AutoSize = true;
            this.lblKazanc.Location = new System.Drawing.Point(516, 90);
            this.lblKazanc.Name = "lblKazanc";
            this.lblKazanc.Size = new System.Drawing.Size(92, 16);
            this.lblKazanc.TabIndex = 6;
            this.lblKazanc.Text = "KAZANÇ: 0 TL";
            // 
            // RaporForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(961, 609);
            this.Controls.Add(this.lblKazanc);
            this.Controls.Add(this.lblRez);
            this.Controls.Add(this.lblArac);
            this.Controls.Add(this.btnOzet);
            this.Controls.Add(this.btnRezervasyon);
            this.Controls.Add(this.btnArac);
            this.Controls.Add(this.dataGridView1);
            this.Name = "RaporForm";
            this.Text = "RaporForm";
            this.Load += new System.EventHandler(this.RaporForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnArac;
        private System.Windows.Forms.Button btnRezervasyon;
        private System.Windows.Forms.Button btnOzet;
        private System.Windows.Forms.Label lblArac;
        private System.Windows.Forms.Label lblRez;
        private System.Windows.Forms.Label lblKazanc;
    }
}