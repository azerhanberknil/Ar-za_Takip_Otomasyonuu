using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Arıza_Takip_Otomasyonu
{
    public partial class kayıt : Form
    {
        public kayıt()
        {
            InitializeComponent();
        }

        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.jet.OLEDB.4.0; Data Source=" + Directory.GetCurrentDirectory() + @"\veritabani.mdb");
        OleDbCommand sorgu = null;
        OleDbDataReader oku = null;

        public void arıza_bilgi()
        {

            cihaz.SelectedText = "Birini Seçiniz";
            arıza.SelectedText = "Birini Seçiniz";
            marka.SelectedText = "Birini Seçiniz";

            baglanti.Open();
            sorgu = new OleDbCommand("Select * from arıza", baglanti);
            oku = sorgu.ExecuteReader();
            while (oku.Read())
            {
                cihaz.Items.Add(oku["cihaz"].ToString());
                arıza.Items.Add(oku["ariza_bilgi"].ToString());
                marka.Items.Add(oku["marka"].ToString());
            }
            sorgu.Dispose();
            baglanti.Close();
        }


        private void kayıt_Load(object sender, EventArgs e)
        {

            arıza_bilgi();
            gsm_num.Text = "+90";
            sabit_num.Text = "+90";
            //label11.Text = arıza.SelectedValue.ToString ();
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult sonuc;
            sonuc = MessageBox.Show("Girilen bilgileri onaylıyormusunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            if (sonuc == DialogResult.Yes)
            {
                if (modeli.Text == "" || seri_number.Text == "" || ek_bilgi.Text == "" || adı.Text == "" || soyadı.Text == "" || adres.Text == "" || gsm_num.Text == "" || sabit_num.Text == "" || e_mail.Text == "")
                {
                    errorProvider1.SetError(modeli, "Boş Geçilemez !!!");
                    errorProvider1.SetError(seri_number, "Boş Geçilemez !!!");
                    errorProvider1.SetError(ek_bilgi, "Boş Geçilemez !!!");
                    errorProvider1.SetError(adı, "Boş Geçilemez !!!");
                    errorProvider1.SetError(soyadı, "Boş Geçilemez !!!");
                    errorProvider1.SetError(adres, "Boş Geçilemez !!!");
                    errorProvider1.SetError(gsm_num, "Boş Geçilemez !!!");
                    errorProvider1.SetError(sabit_num, "Boş Geçilemez !!!");
                    errorProvider1.SetError(e_mail, "Boş Geçilemez !!!");
                }
                else
                {
                    if (arıza.SelectedIndex == -1 || cihaz.SelectedIndex == -1 || marka.SelectedIndex == -1)
                    {
                        //MessageBox.Show("Gerekli alanlardan birini seçiniz !!! ", "Gerekli alanlar boş geçilmez !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        errorProvider1.SetError(cihaz, "Seçim yapılmadı !!!");
                        errorProvider1.SetError(marka, "Seçim yapılmadı !!!");
                        errorProvider1.SetError(arıza, "Seçim yapılmadı !!!");
                    }
                    else
                    {
                        Random rastege = new Random();
                        int takip_number = rastege.Next(1, 99999999);
                        String son_durum = "Sisteme kayıt girişi yapıldı !!!";
                        DateTime giris_tarih = DateTime.Now;

                        try
                        {
                            baglanti.Open();
                            sorgu = new OleDbCommand("insert into takip (Takip_Number,Cihaz_Adi,Marka_Adi,Modeli,Seri_No,Arıza,Giris_Tarih,Ek_Bilgi,Son_Durum,T_Eleman_Adi,T_Eleman_Soyadi) Values (?,?,?,?,?,?,?,?,?,?,?)", baglanti);
                            sorgu.Parameters.AddWithValue("?", takip_number);
                            sorgu.Parameters.AddWithValue("?", cihaz.Text);
                            sorgu.Parameters.AddWithValue("?", marka.Text);
                            sorgu.Parameters.AddWithValue("?", modeli.Text);
                            sorgu.Parameters.AddWithValue("?", seri_number.Text);
                            sorgu.Parameters.AddWithValue("?", arıza.Text);
                            sorgu.Parameters.AddWithValue("?", giris_tarih.ToString());
                            sorgu.Parameters.AddWithValue("?", ek_bilgi.Text);
                            sorgu.Parameters.AddWithValue("?", son_durum);
                            sorgu.Parameters.AddWithValue("?", giris.per_adi);
                            sorgu.Parameters.AddWithValue("?", giris.per_soy);
                            sorgu.ExecuteNonQuery();

                            sorgu = new OleDbCommand("insert into müsteri (takip_number,adı,soyadi,adres,gsm_tel,sabit_tel,e_mail) Values (?,?,?,?,?,?,?)", baglanti);
                            sorgu.Parameters.AddWithValue("?", takip_number);
                            sorgu.Parameters.AddWithValue("?", adı.Text);
                            sorgu.Parameters.AddWithValue("?", soyadı.Text);
                            sorgu.Parameters.AddWithValue("?", adres.Text);
                            sorgu.Parameters.AddWithValue("?", gsm_num.Text);
                            sorgu.Parameters.AddWithValue("?", sabit_num.Text);
                            sorgu.Parameters.AddWithValue("?", e_mail.Text);
                            sorgu.ExecuteNonQuery();

                            sorgu.Dispose();
                            baglanti.Close();
                            MessageBox.Show("Sisteme arıza kaydı işlemi başarı ile girilmiştir !!! ", "Arıza kaydı gerçekleştirildi !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            takip listele = (takip)Application.OpenForms["takip"];
                            listele.listele();
                            groupBox1.Enabled = false;
                            groupBox2.Enabled = false;
                            k_tamamla.Enabled = false;
                            vazgeç.Text = "Kapat";
                        }
                        catch (Exception hata)
                        {
                            MessageBox.Show("Arıza kayıt sisteminde hata oluştu !!!" + hata.Message);
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
