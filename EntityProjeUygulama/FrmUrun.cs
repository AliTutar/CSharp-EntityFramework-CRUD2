using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntityProjeUygulama
{
    public partial class FrmUrun : Form
    {
        public FrmUrun()
        {
            InitializeComponent();
        }
        DbEntityUrunEntities db = new DbEntityUrunEntities();
        private void BtnListeleme_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLURUN.ToList();
           

        }

        private void BtnEkleme_Click(object sender, EventArgs e)
        {
            TBLURUN t = new TBLURUN();
            t.URUNAD = TxtUrunAd.Text;
            t.MARKA = TxtMarka.Text;
            t.STOK = short.Parse(TxtStok.Text);
            t.KATAGORI = int.Parse(CmbKategori.Text);
            t.FIYAT = decimal.Parse(TxtFiyat.Text);
            t.DURUM = true;
            db.TBLURUN.Add(t);
            db.SaveChanges();
            MessageBox.Show("Ürün Ekleme tamamlandı ");

        }

        private void BtnSilme_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);
            var urun = db.TBLURUN.Find(x);
            db.TBLURUN.Remove(urun);
            db.SaveChanges();
            MessageBox.Show("Ürün silme işlemi tamamlandı");
        }

        private void BtnGüncelleme_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);
            var urun = db.TBLURUN.Find(x);
            urun.URUNAD = TxtUrunAd.Text;
            urun.MARKA = TxtMarka.Text;
            urun.FIYAT = decimal.Parse(TxtFiyat.Text);
            urun.STOK = short.Parse(TxtStok.Text);
            urun.KATAGORI = int.Parse(CmbKategori.Text);
            urun.DURUM = true;
            db.SaveChanges();
            MessageBox.Show("Ürün güncelleme tamamlandı");
        }
    }
}
