using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Arıza_Takip_Otomasyonu
{
    public partial class reset_pass : Form
    {
        public reset_pass()
        {
            InitializeComponent();
        }

        OleDbConnection baglanti = veritabani.baglan();
        veritabani calıstır = new veritabani();
        OleDbCommand komut = null;
        OleDbDataReader oku = null;
        string guvenlik_soru = null;
        public static string yetki_tckimlik = null;
        public static string e_posta = null;

        private void reset_load()
      {
            komut = new OleDbCommand("Select guv_soru from giris where yetki=?",baglanti);
            komut.Parameters.AddWithValue("?",giris.kul_adi);
            oku = komut.ExecuteReader();
            if (oku.Read() == true)
            {
                guvenlik_soru = oku["guv_soru"].ToString();
            }
            oku.Close();
            komut.Dispose();
           
            yetki.Text = giris.kul_adi;
            yetki.Enabled = false;
            guv_soru.Text = guvenlik_soru;
            guv_soru.Enabled = false;
      }

        
        private void reset_pass_Load(object sender, EventArgs e)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                reset_load();
                baglanti.Close();
            }
        }

        private void parola_oluştur()
        {
            if (yetki.Text == "" || number.Text == "" || adiniz.Text == "" || soyad.Text == "" || tc_kimlik.Text == "" || guv_soru.Text == "" || cevabı.Text == "" || e_mail.Text == "")
            {
                errorProvider1.SetError(number, "Boş Geçilemez !!!");
                errorProvider1.SetError(adiniz, "Boş Geçilemez !!!");
                errorProvider1.SetError(soyad, "Boş Geçilemez !!!");
                errorProvider1.SetError(tc_kimlik, "Boş Geçilemez !!!");
                errorProvider1.SetError(cevabı, "Boş Geçilemez !!!");
                errorProvider1.SetError(e_mail, "Boş Geçilemez !!!");
            }
            else
            {
                string ad = calıstır.ExecuteScalarSorgusuCalistir("Select yetki from giris where yetki='" + yetki.Text + "'");

                //komut = new OleDbCommand("Select yetki from giris where yetki=@yetki", baglanti);
                //komut.Parameters.AddWithValue("@yetki", yetki.Text);
                //string ad = komut.ExecuteScalar().ToString();
                if (ad == yetki.Text)
                {

                //bool durum = calıstır.DataReaderSorgusuCalistir("Select yetki_number,yetki,adı,soyadi,tc_kimlik,guv_soru,guv_cevap from giris where yetki_number='" + number.Text +"', and yetki='" + ad + "' and adı='" + adiniz.Text + "', and soyadi='" + soyad.Text +"' and tc_kimlik='" + tc_kimlik.Text + "' and guv_soru='" + guv_soru.Text + "', and guv_cevap='" + cevabı.Text + "' and e_mail='" + e_mail.Text + "' and yetki='" + ad + "'");
                    komut = new OleDbCommand("Select yetki_number,yetki,adı,soyadi,tc_kimlik,guv_soru,guv_cevap from giris where yetki_number=@yetki_number and yetki=@yetki and adı=@adi and soyadi=@soyadi and tc_kimlik=@tc_kimlik and guv_soru=@guv_soru and guv_cevap=@guv_cevap and e_mail=@email and yetki=@yetki", baglanti);
                    komut.Parameters.AddWithValue("@yetki_number", number.Text);
                    komut.Parameters.AddWithValue("@yetki", ad);
                    komut.Parameters.AddWithValue("@adi", adiniz.Text);
                    komut.Parameters.AddWithValue("@soyadi", soyad.Text);
                    komut.Parameters.AddWithValue("@tc_kimlik", tc_kimlik.Text);
                    komut.Parameters.AddWithValue("@guv_soru", guv_soru.Text);
                    komut.Parameters.AddWithValue("@guv_cevap", cevabı.Text);
                    komut.Parameters.AddWithValue("@email", e_mail.Text);
                    komut.Parameters.AddWithValue("@yetki", ad);
                    oku = komut.ExecuteReader();
                        if (oku.Read() == true)
                        {
                            this.Hide();
                            yetki_tckimlik = tc_kimlik.Text;
                            e_posta = e_mail.Text;
                            Form sifre_olustur = new sifre_olustur();
                            sifre_olustur.ShowDialog();
                            number.Enabled = false;
                            adiniz.Enabled = false;
                            soyad.Enabled = false;
                            tc_kimlik.Enabled = false;
                            cevabı.Enabled = false;
                            this.Close();

                        }
                        else
                        {
                            MessageBox.Show("Lütfen bilgilerinizi kontrol ediniz !!!", "Sistem Error !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                   
                    
                }
                else
                {
                    MessageBox.Show("Sistem hatası, Lütfen daha sonra tekrar deneyiniz !!!", "Sistem Error !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                   
                }
                komut.Dispose();
            }

        }

        private void parolamı_oluştur_Click(object sender, EventArgs e)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                parola_oluştur();
                baglanti.Close();
            }
            
        }

        private void reset_pass_FormClosing(object sender, FormClosingEventArgs e)
        {
            giris düzenle = (giris)Application.OpenForms["giris"];
            düzenle.p_unut.Enabled = true;
        }

    }
}
