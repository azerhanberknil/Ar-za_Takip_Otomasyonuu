using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization; 

namespace Arıza_Takip_Otomasyonu
{
    public partial class sifre_olustur : Form
    {
        public sifre_olustur()
        {
            InitializeComponent();
        }


        OleDbConnection baglanti = veritabani.baglan();
        OleDbCommand komut = new OleDbCommand();
        metotlar gonder = new metotlar();
        veritabani çalıştır = new veritabani();
        DialogResult sonuc;
        private void y_sifre_TextChanged(object sender, EventArgs e)
        {
            
            if (y_sifre.Text == "")
            {
                errorProvider1.SetError(y_sifre, "Boş Geçilemez !!!");
                sifre_yenile.Enabled = false;
            }
            else
            {
                sifre_yenile.Enabled = true;
            }
        }

        private void y_sifre_tekrar_TextChanged(object sender, EventArgs e)
        {
            if (y_sifre_tekrar.Text == "")
            {
                errorProvider1.SetError(y_sifre_tekrar, " Boş Geçilemez !!!");
                sifre_yenile.Enabled = false;
            }
            else
            {
                sifre_yenile.Enabled = true;
            }
        }

        private void sifre_olustur_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(y_sifre, "Yeni şifrenizi girin");
            toolTip1.SetToolTip(y_sifre_tekrar, "Yeni şifrenizi tekrar girin");
        }

        private void pass_reflesh()
        {
            int reset = 3;
            string yeni_sifre = y_sifre.Text;
            MD5 sifrele = new MD5CryptoServiceProvider();
            string son_sifreleme = Convert.ToBase64String(sifrele.ComputeHash(Encoding.UTF8.GetBytes(yeni_sifre)));
            

            string uye_cift_sifreleme = son_sifreleme;
            SHA1 cift_sifrele = new SHA1CryptoServiceProvider();
            string uye_son_sifreleme = Convert.ToBase64String(cift_sifrele.ComputeHash(Encoding.UTF8.GetBytes(son_sifreleme)));

            if (y_sifre.Text != y_sifre_tekrar.Text)
            {
                MessageBox.Show("Girilen Şifreler biribiri ile tutuşmuyor !!!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else
            {
                try
                {

                  int count = çalıştır.InsertveUpdateSorgusuCalistir("Update [giris] Set [pass]='" + uye_son_sifreleme + "',[kalan_hak]='" + reset + "',[bloke]=False Where [tc_kimlik]='" + reset_pass.yetki_tckimlik + "'");
                    gonder.e_mail_gonder(reset_pass.e_posta, "Şifre değişikliği işleminiz, başarılı bir şekilde gerçekleşmiştir !!!", "Bu mail sistem tarafından bilgilendirme amaçlı gönderilmiştir... ");
                    sonuc = MessageBox.Show("Şifre değişikliği işleminiz, başarılı bir şekilde gerçekleşmiştir !!!, Şifre değişikliği bilgisi E-Mail adresinize gönderilmiştir !!!", "Şifre Değişikliği Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    if (sonuc == DialogResult.OK)
                    {
                        giris düzenle = (giris)Application.OpenForms["giris"];
                        düzenle.p_unut.Text = "Parolanızı Unuttunuz mu ?";
                        düzenle.p_unut.Enabled = false;
                        düzenle.groupBox1.Enabled = true;
                        düzenle.bloke.Visible = false;
                        düzenle.textBox1.Text = null;
                        düzenle.textBox2.Text = null;
                        düzenle.textBox1.Focus();
                        sifre_olustur pass_olus = (sifre_olustur)Application.OpenForms["sifre_olustur"];
                        pass_olus.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Şifre değişikliği yapılırken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Şifre Değişikliği Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                }
            }
        }

        private void sifre_yenile_Click(object sender, EventArgs e)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                pass_reflesh();
                baglanti.Close();
            }
        }
    }
}
