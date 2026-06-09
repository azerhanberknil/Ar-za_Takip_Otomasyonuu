using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Arıza_Takip_Otomasyonu
{
    public partial class cikis_islem : Form
    {
        public cikis_islem()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = veritabani.baglan();
        veritabani calıstır = new veritabani();
        DataTable dt = null;
        DataSet ds = null;
        OleDbCommand komut = null;
        OleDbDataReader dr = null;
        DialogResult sonuc;
        string per_teslim_diger,müs_teslim_diger,teslim_sekli,kargo_firması = null;

        private void Verileri_getir()
        {
            try
            {
                ds = new DataSet();
                dt = new DataTable();

                /////// İki veya Daha fazla Tabloyu Birbirine Bağlama ////////

                dt = calıstır.GetSorgu("Select arıza_bilgi.T_Giris_Tarih,odeme_bilgi.Degisen_Parca,arıza_bilgi.Arıza_Nedeni,a.Donanım,a.Marka,a.Platform,a.Özellik,a.Fiyat,odeme_bilgi.Toplam_Ücret,odeme_bilgi.Ödeme_Sekli,odeme_bilgi.Cekim_Tipi,odeme_bilgi.Taksit_Sayisi,odeme_bilgi.Ödeme_Tarihi,odeme_bilgi.Tc_Kimlik,odeme_bilgi.Adi,odeme_bilgi.Soyadi From ((arıza_kayıt as a) left join odeme_bilgi on a.Takip_id=odeme_bilgi.Takip_id) left join arıza_bilgi on odeme_bilgi.Takip_id=arıza_bilgi.Takip_id Where a.Takip_id=" + Convert.ToInt32(takip.a_takip_id));

                /////// İki Tabloyu Birbirine Bağlama ////////

                //dt = calıstır.GetSorgu("Select arıza_kayıt.Donanım,arıza_kayıt.Marka,arıza_kayıt.Platform,arıza_kayıt.Özellik,arıza_kayıt.Degisecek_Parcalar,arıza_kayıt.Fiyat,odeme_bilgi.Toplam_Ücret From arıza_kayıt INNER JOIN odeme_bilgi ON odeme_bilgi.Takip_id = arıza_kayıt.Takip_id");
               
                ds.Tables.Add(dt);

                DataSet new_ds = calıstır.FlipDataSet(ds); // Flip the DataSet
                DataView my_DataView = new_ds.Tables[0].DefaultView;
                this.dataGridView1.DataSource = my_DataView;
                this.dataGridView1.ColumnHeadersVisible = true;

                //dataGridView1.Columns[0].Width = 100;
                //dataGridView1.Columns[1].Width = 220;
                //dataGridView1.Columns[2].Width = 220;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri bilgileri ve Cihaz takip bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Müşteri ve Cihaz Bilgileri Yüklenemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void personel_bilgi()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                komut = new OleDbCommand("Select * from personel ", baglanti);
                dr = komut.ExecuteReader();
                if(dr.Read() == true)
                {
                    t_a_adısoy.Text = dr["adi"].ToString() + " " + dr["soyadi"].ToString();
                }
                else
                {
                     MessageBox.Show("Müşteri Bilgileri Veritabanından okunamadı !!!","System Error", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                }
                dr.Close();
                baglanti.Close();
            }
        }

        private void cıkıs_islem_kaydet()
        {

            sonuc = MessageBox.Show(takip.a_takip_num + " " +"Takip numaralı cihazın çıkış işlemlerini onaylıyor musunuz ? Bu işlem geri alınamaz !!!", "Çıkış İşlemleri Onay İstediği", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);

            if (sonuc == DialogResult.Yes)
            {
                //try
                //{
                    if (baglanti.State == ConnectionState.Closed)
                    {
                        int count = calıstır.InsertveUpdateSorgusuCalistir("insert into cıkıs_islem(Takip_Number,Son_Kontrol,Cihaz_Teslim,Yapılan_İslem,Acıklama,Teslim_Sekli,Kargo_Firması,Takip_Numarası,Per_Adi_Soyadi,Teslim_Eden,Teslim_Alan,Takip_id) Values('" + Convert.ToInt32(takip.a_takip_num) + "','" + dateTimePicker1.Value.ToString() + "', '" + dateTimePicker2.Value.ToString() + "','" + t_yapılan_islem.Text + "', '" + t_acıklama.Text + "','" + teslim_sekli + "','" + kargo_firması  + "','" + t_takip_number.Text + "','" + t_per_adsoy.Text + "','" + per_teslim_diger + "','" + müs_teslim_diger + "','" + Convert.ToInt32(takip.a_takip_id) + "')");

                        MessageBox.Show(takip.a_takip_num + " " + "Takip numaralı cihazın, çıkış işlemleri başarıyla gerçekleşmiş olup, müşteriye bilgilendirme maili gönderilmiştir...", "Veriler Sisteme Kaydedilmiştir !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cıkıs_yap.Enabled = false;
                        cıkıs_düzen.Enabled = true;
                        groupBox1.Enabled = false;
                        groupBox2.Enabled = false;
                        groupBox7.Enabled = false;
                        groupBox8.Enabled = false;

                        try
                        {
                            calıstır.InsertveUpdateSorgusuCalistir("Update [takip] Set [Cıkıs]=true Where id=" + Convert.ToInt32(takip.a_takip_id));
                            takip düzenle = (takip)Application.OpenForms["takip"];
                            düzenle.cıkıs_tablo();

                            if (düzenle.cıkıs_dataGrid.Rows[0].Cells["id"].Value == null)
                            {
                                düzenle.groupBox10.Enabled = false;
                                düzenle.groupBox10.Enabled = false;
                            }
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show("Takip Tablosunda ödeme onay true işlemi gerçekleştirilirken, sisteminde hata oluştu !!! " + ex.Message, "Onay Bilgileri İşleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }



   
                    }
                //}
                //catch(Exception ex)
                //{
                //    MessageBox.Show(takip.a_takip_num + " " + "Takip numaralı cihazın, çıkış işlemleri yapılırken sistemde hata oluştu... Hata Bilgisi" + " " + ex.Message, "Veriler Sisteme Kaydedilemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //}
            }
        }

        private void cikis_islem_Load(object sender, EventArgs e)
        {
            t_yapılan_islem.Focus();
            this.Text = takip.a_takip_num + " " + "Takip Numaralı Cihazın Teslimat ve Çıkış İşlemleri";
            groupBox1.Text = "Cihaz Genel Bilgileri";
            Verileri_getir();
            personel_bilgi();
            t_m_adsoy.Text = dt.Rows[1]["Adi"].ToString() + " " + dt.Rows[1]["Soyadi"].ToString();
            t_takip_number.Text = "Giriş Yapılmamış...";
            t_per_adsoy.Text = "Giriş Yapılmamış...";
            t_d_adsoy.Text = "Giriş Yapılmamış...";
            t_m_d_adsoy.Text = "Giriş Yapılmamış...";
            per_teslim_diger = t_a_adısoy.Text;
            müs_teslim_diger = t_m_adsoy.Text;
            DateTime c_teslim_tarih = DateTime.Now;
            dateTimePicker2.Value = c_teslim_tarih;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                label18.Enabled = false;
                label19.Enabled = false;
                label22.Enabled = true;
                label23.Enabled = true;
                t_d_adsoy.Enabled = true;
                t_d_adsoy.Text = null;
                t_d_adsoy.Focus();
            }
            else
            {
                label22.Enabled = false;
                label23.Enabled = false;
                t_d_adsoy.Enabled = false;
                t_d_adsoy.Text = "Giriş Yapılmamış...";
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                label24.Enabled = false;
                label21.Enabled = false;
                label17.Enabled = true;
                label20.Enabled = true;
                t_m_d_adsoy.Text = null;
                t_m_d_adsoy.Enabled = true;
                t_m_d_adsoy.Focus();
            }
            else
            {
                label24.Enabled = true;
                label21.Enabled = true;
                label17.Enabled = false;
                label20.Enabled = false;
                t_m_d_adsoy.Enabled = false;
                t_m_d_adsoy.Text = "Giriş Yapılmamış...";
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                   && !char.IsSeparator(e.KeyChar) == true)
            {
                MessageBox.Show("Sadece Alfabetik Harf Girişi Yapılabilir. Örn: Okan Düzgün", "Adınızı ve Soyadınızı Kontrol Edin !!!", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            }
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)
                   && !char.IsSeparator(e.KeyChar) == true)
            {
                MessageBox.Show("Sadece Alfabetik Harf Girişi Yapılabilir. Örn: Okan Düzgün", "Adınızı ve Soyadınızı Kontrol Edin !!!", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            }
        }

      

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (t_kargo.Checked == true)
            {
                groupBox5.Enabled = true;
                t_firma.SelectedIndex = -1;
                t_takip_number.Text = null;
                t_per_adsoy.Text = null;
                checkBox2.Checked = false;
                checkBox2.Enabled = false;
                teslim_sekli = t_kargo.Text;
            }
            else
            {
                groupBox5.Enabled = true;
                t_firma.SelectedIndex = -1;
                t_takip_number.Text = "Giriş Yapılmamış...";
                t_per_adsoy.Text = "Giriş Yapılmamış...";
            }
        }

        private void cıkıs_yap_Click(object sender, EventArgs e)
        {
            cıkıs_islem_kaydet();
        }

        private void t_d_adsoy_TextChanged(object sender, EventArgs e)
        {
            per_teslim_diger = null;
            per_teslim_diger = t_d_adsoy.Text;
        }

        private void t_takip_number_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) == true)
            {
                MessageBox.Show("Sadece numeric değer girişi yapılabilir, Örn: " + takip.a_takip_num + " " + "Girilen değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
            }

        }

        private void t_m_d_adsoy_TextChanged(object sender, EventArgs e)
        {
            müs_teslim_diger = null;
            müs_teslim_diger = t_m_d_adsoy.Text;
        }

        private void t_firma_SelectedIndexChanged(object sender, EventArgs e)
        {
            kargo_firması = null;
            kargo_firması = t_firma.SelectedItem.ToString();
        }

        private void t_elden_CheckedChanged(object sender, EventArgs e)
        {
            if (t_elden.Checked == true)
            {
                groupBox5.Enabled = false;
                t_takip_number.Text = "Giriş Yapılmamış...";
                t_per_adsoy.Text = "Giriş Yapılmamış...";
                checkBox2.Enabled = true;
                teslim_sekli = t_elden.Text;

                if (t_firma.SelectedIndex == -1)
                {
                    kargo_firması = "Giriş Yapılmamış...";
                }
            }
            else
            {
                groupBox5.Enabled = true;
                t_firma.SelectedIndex = -1;
                t_takip_number.Text = null;
                t_per_adsoy.Text = null;
            }
        }

        private void cıkıs_düzen_Click(object sender, EventArgs e)
        {
            this.Close();
        }  
    }
}
