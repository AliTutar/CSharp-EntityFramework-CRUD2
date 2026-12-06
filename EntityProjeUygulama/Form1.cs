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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DbEntityUrunEntities db = new DbEntityUrunEntities();
        private void BtnListele_Click(object sender, EventArgs e)
        {
            var kategori = db.TBLKATAGORI.ToList();
            dataGridView1.DataSource = kategori;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            TBLKATAGORI t = new TBLKATAGORI();
            t.AD = textBox2.Text;
            db.TBLKATAGORI.Add(t);
            db.SaveChanges();
            MessageBox.Show("Ekleme Tamamlandi");
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);
            var ktgr = db.TBLKATAGORI.Find(x);
            db.TBLKATAGORI.Remove(ktgr);
            db.SaveChanges();
            MessageBox.Show("Silme Tamamlandi");
        }

        private void BtnGüncelle_Click(object sender, EventArgs e)
        {

            int x = Convert.ToInt32(textBox1.Text);
            var ktgr = db.TBLKATAGORI.Find(x);
            ktgr.AD = textBox2.Text;
            db.SaveChanges();
            MessageBox.Show("Güncellem Tamamlandı");
        }
    }
}
