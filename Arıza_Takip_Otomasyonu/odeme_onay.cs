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
    public partial class odeme_onay : Form
    {
        public odeme_onay()
        {
            InitializeComponent();
        }

        OleDbConnection baglanti = veritabani.baglan();
        veritabani calıstır = new veritabani();
        OleDbCommand komut = null;
        OleDbDataReader dr = null;
        DataTable doldur,doldur1 = null;
        string odeme_sekli,cekim_tipi,taksit_sayisi,arızalı_parca,degisen_parca = null;
        DialogResult sonuc;

        private void musteri_bilgileri()
        {
            if(baglanti.State == ConnectionState.Closed )
            {
                baglanti.Open();
                komut = new OleDbCommand("Select Tc_Kimlik,adı,soyadi from müsteri Where takip_number=" + Convert.ToInt32(takip.a_takip_num) + "", baglanti);
                dr = komut.ExecuteReader();
                if (dr.Read() == true)
                {
                    textBox1.Text = dr["Tc_Kimlik"].ToString();
                    textBox2.Text = dr["adı"].ToString();
                    textBox3.Text = dr["soyadi"].ToString();
                    textBox4.Text = dataGridView2.CurrentRow.Cells["Toplam_Ücret"].Value.ToString();
                }
                dr.Close();
                baglanti.Close();
            }
        }

        private void degisen_parcalar()
        {
            doldur1 = new DataTable();
            doldur1 = calıstır.SelectSorgusuCalistir("Select [Donanım],[Marka],[Platform],[Özellik],[Fiyat] From [arıza_kayıt] Where [Takip_Number]='" + takip.a_takip_num + "'");
            dataGridView1.DataSource = doldur1;
            dataGridView1.Columns["Donanım"].Width = 90;
            dataGridView1.Columns["Marka"].Width = 90;
            dataGridView1.Columns["Platform"].Width = 90;
            dataGridView1.Columns["Özellik"].Width = 221;

            doldur = new DataTable();
            doldur = calıstır.SelectSorgusuCalistir("Select [T_Giris_Tarih],[Arızalı_Parca],[A_P_Diger],[Arıza_Nedeni],[D_Diger_Parca],[Toplam_Ücret]  From [arıza_bilgi] Where [Takip_Number]='" + takip.a_takip_num + "'");
            dataGridView2.DataSource = doldur;
            dataGridView2.Columns["Toplam_Ücret"].Width = 88;
            dataGridView2.Columns["D_Diger_Parca"].Width = 111;
            dataGridView2.Columns["A_P_Diger"].Width = 72;
            dataGridView2.Columns["Arıza_Nedeni"].Width = 120;
            arızalı_parca = dataGridView2.CurrentRow.Cells["Arızalı_Parca"].Value.ToString();
            groupBox1.Text = takip.a_takip_num + " " + "Takip numaralı cihazin degişmesi gereken parçaları !!!";
            groupBox2.Text = takip.a_takip_num + " " + "Takip numaralı cihazin arıza kaydı bilgileri !!!";
        }


        private void odeme_onay_Load(object sender, EventArgs e)
        {
            degisen_parcalar();
            musteri_bilgileri();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                odeme_sekli = "Kredi Kartı";
                groupBox7.Enabled = true;
            }
            else
            {
           
                groupBox7.Enabled = false;
                comboBox1.SelectedIndex = -1;
                radioButton3.Checked = true;

            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                odeme_sekli = "Nakit";
            }
            else
            {
                
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked == true)
            {
                cekim_tipi = "Tek Çekim";
            }
            
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked == true)
            {
                cekim_tipi = "Kredi Kartı";
                comboBox1.Enabled = true;
            }
            else
            {
                comboBox1.Enabled = false;

            }
        }


        private void odemeyi_onayla()
        {
            DateTime odeme_tarihi = DateTime.Now;

            for (int i = 0; i < doldur1.Rows.Count; i++)
            {
                degisen_parca += doldur1.Rows[i]["Donanım"].ToString() + ",";
            }

            sonuc = MessageBox.Show("Cihaz Ödeme Bilgilerini Onaylıyor musunuz ?", "Ödeme Bilgileri Onay !!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

            if (sonuc == DialogResult.Yes)
            {
                try
                {
                    calıstır.InsertveUpdateSorgusuCalistir("insert into odeme_bilgi(Takip_Number,Arızalı_Parca,Degisen_Parca,Toplam_Ücret,Tc_Kimlik,Adi,Soyadi,Ödenecek_Tutar,Ödeme_Tarihi,Ödeme_Sekli,Cekim_Tipi,Taksit_Sayisi,Takip_id) Values('" + Convert.ToInt32(takip.a_takip_num) + "','" + arızalı_parca + "', '" + degisen_parca + "', '" + textBox4.Text + "' , '" + textBox1.Text + "', '" + textBox2.Text + "', '" + textBox3.Text + "', '" + textBox4.Text + "','" + odeme_tarihi.ToString() + "', '" + odeme_sekli + "', '" + cekim_tipi + "', '" + taksit_sayisi + "', '" + Convert.ToInt32(takip.a_takip_id) + "')");
                    groupBox1.Enabled = false;
                    groupBox4.Enabled = false;

                    try
                    {
                        calıstır.InsertveUpdateSorgusuCalistir("Update [takip] Set [Ödeme_Durum]=true Where id=" + Convert.ToInt32(takip.a_takip_id));
                        takip düzenle = (takip)Application.OpenForms["takip"];
                        düzenle.odeme_tablo();
                        düzenle.cıkıs_tablo();

                        if (düzenle.odeme_dataGrid.Rows[0].Cells["id"].Value == null)
                        {
                            düzenle.groupBox7.Enabled = false;
                            düzenle.groupBox9.Enabled = false;
                        }

                        fiyat_hesap.Enabled = false;
                        islem_onay.Enabled = true;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Takip Tablosunda ödeme onay true işlemi gerçekleştirilirken, sisteminde hata oluştu !!! " + ex.Message, "Onay Bilgileri İşleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                    MessageBox.Show(takip.a_takip_num + " " + "Numaralı cihazın ödeme onay kaydı girilmiştir...", "Kayıt İşlemi Başarılı !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ödeme onay kayıt işlemi gerçekleştirilirken, sisteminde hata oluştu !!! " + ex.Message, "Onay Bilgileri İşleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
            }
        }


        private void fiyat_hesap_Click(object sender, EventArgs e)
        {
            odemeyi_onayla();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                taksit_sayisi = comboBox1.SelectedItem.ToString();
            }
            else
            {
                taksit_sayisi = "Taksit sayisi girişi yapılmamış.";

            }
        }

        private void islem_onay_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
