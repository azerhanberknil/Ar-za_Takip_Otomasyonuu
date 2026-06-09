using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Net;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Globalization;

namespace Arıza_Takip_Otomasyonu
{
       
    public partial class giris : Form
    {
        public giris()
        {
            InitializeComponent();
        }

        OleDbConnection baglanti = veritabani.baglan();
        OleDbCommand sorgu = null;
        OleDbDataReader dr = null;
        public static string kul_adi = null;
        public static string per_adi = null;
        public static string per_soy = null;
        metotlar gonder = new metotlar();

        private void uye_giris()
        {
            int kalan = 0;
            int giris = 0;
            int hak = 3;
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                errorProvider1.SetError(textBox1, "Boş Geçilemez !!!");
                errorProvider1.SetError(textBox2, "Boş Geçilemez !!!");
            }
            else
            {
                string yeni_sifre = textBox2.Text;
                MD5 sifrele = new MD5CryptoServiceProvider();
                string son_sifreleme = Convert.ToBase64String(sifrele.ComputeHash(Encoding.UTF8.GetBytes(yeni_sifre)));

                string uye_cift_sifreleme = son_sifreleme;
                SHA1 cift_sifrele = new SHA1CryptoServiceProvider();
                string uye_son_sifreleme = Convert.ToBase64String(cift_sifrele.ComputeHash(Encoding.UTF8.GetBytes(son_sifreleme)));
                
                sorgu = new OleDbCommand("Select * From giris Where yetki=@yetki", baglanti);
                sorgu.Parameters.AddWithValue("@yetki", textBox1.Text);
                dr = sorgu.ExecuteReader();
                if (dr.Read() == true)
                {
                    sorgu = new OleDbCommand("Select * From giris where yetki=@yetki and (pass=@pass and + bloke=false)", baglanti);
                    sorgu.Parameters.AddWithValue("@yetki", textBox1.Text);
                    sorgu.Parameters.AddWithValue("@pass", uye_son_sifreleme);
                    dr = sorgu.ExecuteReader();
                    if (dr.Read() == true)
                    { 
                        per_adi = dr["adı"].ToString();
                        per_soy = dr["soyadi"].ToString();
                        takip takip = new takip();
                        takip.Show();
                        sorgu = new OleDbCommand("Update giris set kalan_hak=@hak Where yetki=@yetki", baglanti);
                        sorgu.Parameters.AddWithValue("@hak", hak);
                        sorgu.Parameters.AddWithValue("@yetki", textBox1.Text);
                        sorgu.ExecuteNonQuery();
                        gonder.GetIp("Arıza Takip Otomasyonu Sisteme Giriş");
                        this.Hide();
                    }
                    else
                    {
                        sorgu = new OleDbCommand("Select * From giris where yetki=@yetki",baglanti);
                        sorgu.Parameters.AddWithValue("@yetki",textBox1 .Text);
                        dr = sorgu.ExecuteReader();
                        if (dr.Read() == true)
                        {
                            if (dr["kalan_hak"].ToString() == "0")
                            {
                                DialogResult sonuc;
                                sonuc = MessageBox.Show("Şifreniz güvenliğiniz için bloke Edilmiştir !!! Bloke kaldırmak istiyor musunuz ?", "Hata", MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);

                                if (sonuc == DialogResult.Yes)
                                {   
                                    p_unut.Font = new Font(p_unut.Font, FontStyle.Bold);
                                    p_unut.ForeColor = Color.Maroon;
                                    p_unut.Text = "Parolanızı sıfırlayın !!!";
                                    p_unut.Visible = true;
                                    p_unut.Enabled = false;
                                    kapat.Visible = true;
                                    groupBox1.Enabled = false;
                                    reset_pass reset = new reset_pass();
                                    reset.ShowDialog();
                                }
                                else
                                {
                                    Application.Exit();
                                }
                            }
                            else
                            {
                                int k_hak = Convert.ToInt32(dr["kalan_hak"].ToString());
                                giris++;
                                kalan = k_hak - giris;
                                sorgu = new OleDbCommand("Update giris set kalan_hak=@hak Where yetki=@yetki", baglanti);
                                sorgu.Parameters.AddWithValue("@hak",kalan);
                                sorgu.Parameters.AddWithValue("@yetki", textBox1.Text);
                                sorgu.ExecuteNonQuery();

                                MessageBox.Show("Şifrenizi Hatalı Girdiniz !!! Kalan Giriş Hakkınız " + kalan, "Geçersiz Kullanıcı Girişi", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                textBox2.Text = null;
                                textBox2.Focus();
                                p_unut.Font = new Font(p_unut.Font, FontStyle.Bold);
                                p_unut.Visible = true;
                                if (kalan == 0)
                                {
                                    sorgu = new OleDbCommand("Update giris set kalan_hak=@hak,bloke=True Where yetki=@yetki", baglanti);
                                    sorgu.Parameters.AddWithValue("@hak", kalan);
                                    sorgu.Parameters.AddWithValue("@yetki", textBox1.Text);
                                    sorgu.ExecuteNonQuery();
                                    bloke.Visible = true;
                                    bloke.Text = "Şifreniz Bloke Edilmiştir !!!";
                                    
                                    DialogResult sonuc;
                                    sonuc = MessageBox.Show("Şifreniz güvenliğiniz için bloke Edilmiştir !!! Bloke kaldırmak istiyor musunuz ?", "Hata", MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);

                                    if (sonuc == DialogResult.Yes)
                                    {
                                        p_unut.Font = new Font(p_unut.Font, FontStyle.Bold);
                                        p_unut.ForeColor = Color.Maroon;
                                        p_unut.Text = "Parolanızı sıfırlayın !!!";
                                        p_unut.Enabled = false;
                                        kapat.Visible = true;
                                        groupBox1.Enabled = false;
                                        reset_pass reset = new reset_pass();
                                        reset.ShowDialog();
                                    }
                                    else
                                    {
                                        Application.Exit();
                                    }
                                    
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Kullanici Sistemde Bulunamadı !!!", "Geçersiz Kullanici Girişi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    textBox1.Text = null;
                    textBox2.Text = null;
                    textBox1.Focus();
                }
                sorgu.Dispose();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            kul_adi = textBox1.Text;
            baglanti.Open();
            uye_giris();
            baglanti.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.AcceptButton = button1;
        }

        private void giris_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void p_unut_Click(object sender, EventArgs e)
        {
            Form reset_pass = new reset_pass();
            reset_pass.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            kul_adi = gonder.IlkHarfleriBuyut(textBox1.Text);
            textBox1.Text = kul_adi;
        }
    }
}
