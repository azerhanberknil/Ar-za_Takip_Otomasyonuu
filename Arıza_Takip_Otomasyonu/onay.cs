using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace Arıza_Takip_Otomasyonu
{
    public partial class onay : Form
    {
        public onay()
        {
            InitializeComponent();
        }

        OleDbCommand sorgu = null;
        OleDbDataReader dr = null;

        private void vazgeç_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void onay_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
            acıklama.SetToolTip(textBox1, "Mevcut Şifrenizi giriniz");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            textBox1.Text = null;
        }

        private void sifre_onay()
        {
            if (textBox1.Text == "")
            {
                errorProvider1.SetError(textBox1, "Boş Geçilemez !!!");
            }
            else
            {
                //if (textBox1.Text.Length == 8)
                //{
                    string mevcut_sifre = textBox1.Text;

                    MD5 sifrele = new MD5CryptoServiceProvider();
                    string son_sifreleme = Convert.ToBase64String(sifrele.ComputeHash(Encoding.UTF8.GetBytes(mevcut_sifre)));

                    string uye_cift_sifreleme = son_sifreleme;
                    SHA1 cift_sifrele = new SHA1CryptoServiceProvider();
                    string uye_son_sifreleme = Convert.ToBase64String(cift_sifrele.ComputeHash(Encoding.UTF8.GetBytes(son_sifreleme)));

                    OleDbConnection baglanti = veritabani.baglan();
                    baglanti.Open();
                    sorgu = new OleDbCommand("Select [yetki],[pass] From [giris] Where [yetki]=? And [pass]=?", baglanti);
                    sorgu.Parameters.AddWithValue("?", giris.kul_adi);
                    sorgu.Parameters.AddWithValue("?", uye_son_sifreleme);
                    dr = sorgu.ExecuteReader();
                    if (dr.Read() == true)
                    {
                        takip ayarlar = (takip)Application.OpenForms["takip"];
                        ayarlar.panel_ayar.Enabled = true;
                        ayarlar.groupBox18.Enabled = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Mevcut şifrenizi hatalı girdiniz !!!", "Doğrulama Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        textBox1.Text = null;
                        textBox1.Focus();
                    }
                    sorgu.Dispose();
                    baglanti.Close();
                    baglanti.Dispose();
                //}
                //else
                //{
                //    MessageBox.Show("Mevcut Şifreniz 8 rakamdan az olamaz !!!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //    textBox1.Text = null;
                //}

            }
        }

        private void onayla_Click(object sender, EventArgs e)
        {
            sifre_onay();
        }
    }
}
