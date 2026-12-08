namespace arackira
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabAna;
        private System.Windows.Forms.TabPage tabGenel;
        private System.Windows.Forms.TabPage tabKiralama;
        private System.Windows.Forms.DataGridView dgvAraclar;
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.Button btnYenile;

        private System.Windows.Forms.Label lblAracPlaka;
        private System.Windows.Forms.TextBox txtAracPlaka;
        private System.Windows.Forms.Label lblAracMarka;
        private System.Windows.Forms.TextBox txtAracMarka;
        private System.Windows.Forms.Label lblAracModel;
        private System.Windows.Forms.TextBox txtAracModel;
        private System.Windows.Forms.Label lblAracUcret;
        private System.Windows.Forms.TextBox txtAracUcret;
        private System.Windows.Forms.Label lblAracTuru;
        private System.Windows.Forms.ComboBox cmbAracTuru;
        private System.Windows.Forms.Button btnAracEkle;

        private System.Windows.Forms.Label lblBakimAciklama;
        private System.Windows.Forms.TextBox txtBakimAciklama;
        private System.Windows.Forms.Label lblBakimUcret;
        private System.Windows.Forms.TextBox txtBakimUcret;
        private System.Windows.Forms.Button btnBakimaGonder;
        private System.Windows.Forms.Button btnBakimdanCikar;

        private System.Windows.Forms.Label lblYeniAdSoyad;
        private System.Windows.Forms.TextBox txtYeniAdSoyad;
        private System.Windows.Forms.Label lblYeniTelefon;
        private System.Windows.Forms.TextBox txtYeniTelefon;
        private System.Windows.Forms.Label lblYeniEhliyet;
        private System.Windows.Forms.TextBox txtYeniEhliyet;
        private System.Windows.Forms.Button btnMusteriEkle;

        private System.Windows.Forms.Label lblOdemeTuru;
        private System.Windows.Forms.ComboBox cmbOdemeTuru;
        private System.Windows.Forms.Label lblAraclar;
        private System.Windows.Forms.Label lblMusteriler;
        private System.Windows.Forms.Label lblMusteriSec;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblAracSec;
        private System.Windows.Forms.ComboBox cmbArac;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnKirala;
        private System.Windows.Forms.Button btnTeslimAl;
        private System.Windows.Forms.DataGridView dgvKiralamalar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabAna = new System.Windows.Forms.TabControl();
            this.tabGenel = new System.Windows.Forms.TabPage();
            this.btnYenile = new System.Windows.Forms.Button();

            this.lblAracPlaka = new System.Windows.Forms.Label();
            this.txtAracPlaka = new System.Windows.Forms.TextBox();
            this.lblAracMarka = new System.Windows.Forms.Label();
            this.txtAracMarka = new System.Windows.Forms.TextBox();
            this.lblAracModel = new System.Windows.Forms.Label();
            this.txtAracModel = new System.Windows.Forms.TextBox();
            this.lblAracUcret = new System.Windows.Forms.Label();
            this.txtAracUcret = new System.Windows.Forms.TextBox();
            this.lblAracTuru = new System.Windows.Forms.Label();
            this.cmbAracTuru = new System.Windows.Forms.ComboBox();
            this.btnAracEkle = new System.Windows.Forms.Button();

            this.lblBakimAciklama = new System.Windows.Forms.Label();
            this.txtBakimAciklama = new System.Windows.Forms.TextBox();
            this.lblBakimUcret = new System.Windows.Forms.Label();
            this.txtBakimUcret = new System.Windows.Forms.TextBox();
            this.btnBakimaGonder = new System.Windows.Forms.Button();
            this.btnBakimdanCikar = new System.Windows.Forms.Button();

            this.lblYeniAdSoyad = new System.Windows.Forms.Label();
            this.txtYeniAdSoyad = new System.Windows.Forms.TextBox();
            this.lblYeniTelefon = new System.Windows.Forms.Label();
            this.txtYeniTelefon = new System.Windows.Forms.TextBox();
            this.lblYeniEhliyet = new System.Windows.Forms.Label();
            this.txtYeniEhliyet = new System.Windows.Forms.TextBox();
            this.btnMusteriEkle = new System.Windows.Forms.Button();

            this.lblMusteriler = new System.Windows.Forms.Label();
            this.lblAraclar = new System.Windows.Forms.Label();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.dgvAraclar = new System.Windows.Forms.DataGridView();
            this.tabKiralama = new System.Windows.Forms.TabPage();
            this.dgvKiralamalar = new System.Windows.Forms.DataGridView();
            this.btnTeslimAl = new System.Windows.Forms.Button();
            this.btnKirala = new System.Windows.Forms.Button();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblOdemeTuru = new System.Windows.Forms.Label();
            this.cmbOdemeTuru = new System.Windows.Forms.ComboBox();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.cmbArac = new System.Windows.Forms.ComboBox();
            this.lblAracSec = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblMusteriSec = new System.Windows.Forms.Label();

            this.tabAna.SuspendLayout();
            this.tabGenel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            this.tabKiralama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).BeginInit();
            this.SuspendLayout();

            // tabAna
            this.tabAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAna.Controls.Add(this.tabGenel);
            this.tabAna.Controls.Add(this.tabKiralama);
            this.tabAna.Location = new System.Drawing.Point(0, 0);
            this.tabAna.Name = "tabAna";
            this.tabAna.SelectedIndex = 0;
            this.tabAna.Size = new System.Drawing.Size(920, 520);

            // tabGenel
            this.tabGenel.Controls.Add(this.btnYenile);
            this.tabGenel.Controls.Add(this.lblAracPlaka);
            this.tabGenel.Controls.Add(this.txtAracPlaka);
            this.tabGenel.Controls.Add(this.lblAracMarka);
            this.tabGenel.Controls.Add(this.txtAracMarka);
            this.tabGenel.Controls.Add(this.lblAracModel);
            this.tabGenel.Controls.Add(this.txtAracModel);
            this.tabGenel.Controls.Add(this.lblAracUcret);
            this.tabGenel.Controls.Add(this.txtAracUcret);
            this.tabGenel.Controls.Add(this.lblAracTuru);
            this.tabGenel.Controls.Add(this.cmbAracTuru);
            this.tabGenel.Controls.Add(this.btnAracEkle);
            this.tabGenel.Controls.Add(this.lblBakimAciklama);
            this.tabGenel.Controls.Add(this.txtBakimAciklama);
            this.tabGenel.Controls.Add(this.lblBakimUcret);
            this.tabGenel.Controls.Add(this.txtBakimUcret);
            this.tabGenel.Controls.Add(this.btnBakimaGonder);
            this.tabGenel.Controls.Add(this.btnBakimdanCikar);
            this.tabGenel.Controls.Add(this.lblYeniAdSoyad);
            this.tabGenel.Controls.Add(this.txtYeniAdSoyad);
            this.tabGenel.Controls.Add(this.lblYeniTelefon);
            this.tabGenel.Controls.Add(this.txtYeniTelefon);
            this.tabGenel.Controls.Add(this.lblYeniEhliyet);
            this.tabGenel.Controls.Add(this.txtYeniEhliyet);
            this.tabGenel.Controls.Add(this.btnMusteriEkle);
            this.tabGenel.Controls.Add(this.lblMusteriler);
            this.tabGenel.Controls.Add(this.lblAraclar);
            this.tabGenel.Controls.Add(this.dgvMusteriler);
            this.tabGenel.Controls.Add(this.dgvAraclar);
            this.tabGenel.Location = new System.Drawing.Point(4, 22);
            this.tabGenel.Name = "tabGenel";
            this.tabGenel.Padding = new System.Windows.Forms.Padding(8);
            this.tabGenel.Text = "Araçlar ve Müşteriler";

            // lblAraclar
            this.lblAraclar.AutoSize = true;
            this.lblAraclar.Location = new System.Drawing.Point(14, 10);
            this.lblAraclar.Text = "Araç Listesi";

            // dgvAraclar
            this.dgvAraclar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.Location = new System.Drawing.Point(14, 28);
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.Size = new System.Drawing.Size(876, 128);

            // lblAracPlaka
            this.lblAracPlaka.AutoSize = true;
            this.lblAracPlaka.Location = new System.Drawing.Point(14, 165);
            this.lblAracPlaka.Text = "Plaka:";

            // txtAracPlaka
            this.txtAracPlaka.Location = new System.Drawing.Point(54, 162);
            this.txtAracPlaka.Size = new System.Drawing.Size(105, 20);

            // lblAracMarka
            this.lblAracMarka.AutoSize = true;
            this.lblAracMarka.Location = new System.Drawing.Point(168, 165);
            this.lblAracMarka.Text = "Marka:";

            // txtAracMarka
            this.txtAracMarka.Location = new System.Drawing.Point(212, 162);
            this.txtAracMarka.Size = new System.Drawing.Size(115, 20);

            // lblAracModel
            this.lblAracModel.AutoSize = true;
            this.lblAracModel.Location = new System.Drawing.Point(336, 165);
            this.lblAracModel.Text = "Model:";

            // txtAracModel
            this.txtAracModel.Location = new System.Drawing.Point(378, 162);
            this.txtAracModel.Size = new System.Drawing.Size(115, 20);

            // lblAracUcret
            this.lblAracUcret.AutoSize = true;
            this.lblAracUcret.Location = new System.Drawing.Point(502, 165);
            this.lblAracUcret.Text = "Ücret:";

            // txtAracUcret
            this.txtAracUcret.Location = new System.Drawing.Point(540, 162);
            this.txtAracUcret.Size = new System.Drawing.Size(85, 20);

            // lblAracTuru
            this.lblAracTuru.AutoSize = true;
            this.lblAracTuru.Location = new System.Drawing.Point(634, 165);
            this.lblAracTuru.Text = "Tür:";

            // cmbAracTuru
            this.cmbAracTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAracTuru.Location = new System.Drawing.Point(660, 161);
            this.cmbAracTuru.Size = new System.Drawing.Size(110, 21);

            // btnAracEkle
            this.btnAracEkle.Location = new System.Drawing.Point(780, 160);
            this.btnAracEkle.Size = new System.Drawing.Size(110, 24);
            this.btnAracEkle.Text = "Araç Ekle";
            this.btnAracEkle.Click += new System.EventHandler(this.btnAracEkle_Click);

            // lblBakimAciklama
            this.lblBakimAciklama.AutoSize = true;
            this.lblBakimAciklama.Location = new System.Drawing.Point(14, 194);
            this.lblBakimAciklama.Text = "Bakım Notu:";

            // txtBakimAciklama
            this.txtBakimAciklama.Location = new System.Drawing.Point(84, 191);
            this.txtBakimAciklama.Size = new System.Drawing.Size(310, 20);

            // lblBakimUcret
            this.lblBakimUcret.AutoSize = true;
            this.lblBakimUcret.Location = new System.Drawing.Point(404, 194);
            this.lblBakimUcret.Text = "Maliyet:";

            // txtBakimUcret
            this.txtBakimUcret.Location = new System.Drawing.Point(454, 191);
            this.txtBakimUcret.Size = new System.Drawing.Size(136, 20);

            // btnBakimaGonder
            this.btnBakimaGonder.Location = new System.Drawing.Point(602, 190);
            this.btnBakimaGonder.Size = new System.Drawing.Size(138, 24);
            this.btnBakimaGonder.Text = "Bakıma Gönder";
            this.btnBakimaGonder.Click += new System.EventHandler(this.btnBakimaGonder_Click);

            // btnBakimdanCikar
            this.btnBakimdanCikar.Location = new System.Drawing.Point(748, 190);
            this.btnBakimdanCikar.Size = new System.Drawing.Size(142, 24);
            this.btnBakimdanCikar.Text = "Bakımdan Çıkar";
            this.btnBakimdanCikar.Click += new System.EventHandler(this.btnBakimdanCikar_Click);

            // lblMusteriler
            this.lblMusteriler.AutoSize = true;
            this.lblMusteriler.Location = new System.Drawing.Point(14, 222);
            this.lblMusteriler.Text = "Müşteri Listesi";

            // dgvMusteriler
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.Location = new System.Drawing.Point(14, 240);
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.Size = new System.Drawing.Size(876, 155);

            // lblYeniAdSoyad
            this.lblYeniAdSoyad.AutoSize = true;
            this.lblYeniAdSoyad.Location = new System.Drawing.Point(14, 408);
            this.lblYeniAdSoyad.Text = "Ad Soyad:";

            // txtYeniAdSoyad
            this.txtYeniAdSoyad.Location = new System.Drawing.Point(76, 405);
            this.txtYeniAdSoyad.Size = new System.Drawing.Size(170, 20);

            // lblYeniTelefon
            this.lblYeniTelefon.AutoSize = true;
            this.lblYeniTelefon.Location = new System.Drawing.Point(256, 408);
            this.lblYeniTelefon.Text = "Telefon:";

            // txtYeniTelefon
            this.txtYeniTelefon.Location = new System.Drawing.Point(306, 405);
            this.txtYeniTelefon.Size = new System.Drawing.Size(130, 20);

            // lblYeniEhliyet
            this.lblYeniEhliyet.AutoSize = true;
            this.lblYeniEhliyet.Location = new System.Drawing.Point(446, 408);
            this.lblYeniEhliyet.Text = "Ehliyet No:";

            // txtYeniEhliyet
            this.txtYeniEhliyet.Location = new System.Drawing.Point(508, 405);
            this.txtYeniEhliyet.Size = new System.Drawing.Size(130, 20);

            // btnMusteriEkle
            this.btnMusteriEkle.Location = new System.Drawing.Point(650, 403);
            this.btnMusteriEkle.Size = new System.Drawing.Size(125, 28);
            this.btnMusteriEkle.Text = "Müşteri Ekle";
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);

            // btnYenile
            this.btnYenile.Location = new System.Drawing.Point(790, 403);
            this.btnYenile.Size = new System.Drawing.Size(100, 28);
            this.btnYenile.Text = "Listeyi Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            // tabKiralama
            this.tabKiralama.Controls.Add(this.dgvKiralamalar);
            this.tabKiralama.Controls.Add(this.btnTeslimAl);
            this.tabKiralama.Controls.Add(this.btnKirala);
            this.tabKiralama.Controls.Add(this.dtpBitis);
            this.tabKiralama.Controls.Add(this.lblOdemeTuru);
            this.tabKiralama.Controls.Add(this.cmbOdemeTuru);
            this.tabKiralama.Controls.Add(this.lblBitis);
            this.tabKiralama.Controls.Add(this.dtpBaslangic);
            this.tabKiralama.Controls.Add(this.lblBaslangic);
            this.tabKiralama.Controls.Add(this.cmbArac);
            this.tabKiralama.Controls.Add(this.lblAracSec);
            this.tabKiralama.Controls.Add(this.cmbMusteri);
            this.tabKiralama.Controls.Add(this.lblMusteriSec);
            this.tabKiralama.Location = new System.Drawing.Point(4, 22);
            this.tabKiralama.Name = "tabKiralama";
            this.tabKiralama.Padding = new System.Windows.Forms.Padding(8);
            this.tabKiralama.Text = "Kiralama İşlemi";

            // lblMusteriSec
            this.lblMusteriSec.AutoSize = true;
            this.lblMusteriSec.Location = new System.Drawing.Point(16, 18);
            this.lblMusteriSec.Text = "Müşteri:";

            // cmbMusteri
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Location = new System.Drawing.Point(110, 15);
            this.cmbMusteri.Size = new System.Drawing.Size(260, 21);

            // lblAracSec
            this.lblAracSec.AutoSize = true;
            this.lblAracSec.Location = new System.Drawing.Point(16, 52);
            this.lblAracSec.Text = "Müsait Araç:";

            // cmbArac
            this.cmbArac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArac.Location = new System.Drawing.Point(110, 49);
            this.cmbArac.Size = new System.Drawing.Size(260, 21);

            // lblBaslangic
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(400, 18);
            this.lblBaslangic.Text = "Başlangıç:";

            // dtpBaslangic
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(480, 15);
            this.dtpBaslangic.Size = new System.Drawing.Size(140, 20);

            // lblBitis
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(400, 52);
            this.lblBitis.Text = "Bitiş:";

            // dtpBitis
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(480, 49);
            this.dtpBitis.Size = new System.Drawing.Size(140, 20);

            // lblOdemeTuru
            this.lblOdemeTuru.AutoSize = true;
            this.lblOdemeTuru.Location = new System.Drawing.Point(400, 76);
            this.lblOdemeTuru.Text = "Ödeme:";

            // cmbOdemeTuru
            this.cmbOdemeTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTuru.Location = new System.Drawing.Point(480, 73);
            this.cmbOdemeTuru.Size = new System.Drawing.Size(140, 21);

            // btnKirala
            this.btnKirala.Location = new System.Drawing.Point(650, 15);
            this.btnKirala.Size = new System.Drawing.Size(150, 32);
            this.btnKirala.Text = "Kiralama Oluştur";
            this.btnKirala.Click += new System.EventHandler(this.btnKirala_Click);

            // btnTeslimAl
            this.btnTeslimAl.Location = new System.Drawing.Point(650, 52);
            this.btnTeslimAl.Size = new System.Drawing.Size(150, 32);
            this.btnTeslimAl.Text = "Seçiliyi Teslim Al";
            this.btnTeslimAl.Click += new System.EventHandler(this.btnTeslimAl_Click);

            // dgvKiralamalar
            this.dgvKiralamalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKiralamalar.Location = new System.Drawing.Point(16, 102);
            this.dgvKiralamalar.ReadOnly = true;
            this.dgvKiralamalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKiralamalar.Size = new System.Drawing.Size(874, 368);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 520);
            this.Controls.Add(this.tabAna);
            this.Name = "Form1";
            this.Text = "Araç Kiralama Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.tabAna.ResumeLayout(false);
            this.tabGenel.ResumeLayout(false);
            this.tabGenel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            this.tabKiralama.ResumeLayout(false);
            this.tabKiralama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}