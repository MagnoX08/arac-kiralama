using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira
{
    public partial class Form1 : Form
    {
        private readonly VeriTabani _veriTabani;
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;

        private List<Arac> _araclar = new List<Arac>();
        private List<Musteri> _musteriler = new List<Musteri>();

        public Form1()
        {
            InitializeComponent();

            const string baglantiCumlesi =
                "Host=localhost;Port=5432;Database=arackira_db;Username=postgres;Password=postgres;";

            _veriTabani = new VeriTabani(baglantiCumlesi);
            _aracDeposu = new AracDeposu(_veriTabani);
            _musteriDeposu = new MusteriDeposu(_veriTabani);
            _kiralamaDeposu = new KiralamaDeposu(_veriTabani);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            _araclar = _aracDeposu.TumAraclariGetir();
            _musteriler = _musterilerYukle();

            // Form üzerindeki ComboBox ve DataGridView kontrollerini burada doldurabiliriz
            // Örn. cmbMusteri.DataSource = _musteriler;
            //      cmbArac.DataSource = _araclar.Where(a => a.KiralanabilirMi()).ToList();
            //      dgvKiralamalar.DataSource = _kiralamaDeposu.AktifKiralamalariGetir();
        }

        private List<Musteri> _musterilerYukle()
        {
            return _musteriDeposu.TumMusterileriGetir();
        }
    }
}