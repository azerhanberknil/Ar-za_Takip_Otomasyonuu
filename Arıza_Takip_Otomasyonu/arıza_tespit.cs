using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Arıza_Takip_Otomasyonu
{
    public partial class arıza_tespit : Form
    {
        public arıza_tespit()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = veritabani.baglan();
        veritabani baglan = new veritabani();
        metotlar gonder = new metotlar();
        OleDbDataAdapter adap = null;
        DataSet ds = null;
        DataTable dt = null;
        DialogResult sonuc;
        BindingSource bsource = new BindingSource();
        public static int fiyat_toplam = 0;
        public static int urun_toplam_f = 0;
        public static int check_index = -1;
        public static string model_isim = null;
        string parca_diger, parca_degisen = null;

        private void Verileri_getir()
        {
            try
            {
                ds = new DataSet();
                dt = new DataTable();

                dt = baglan.GetSorgu("Select * from [takip] where [Takip_Number]=" + takip.a_takip_num);
                ds.Tables.Add(dt);

                DataSet new_ds = baglan.FlipDataSet(ds); // Flip the DataSet
                DataView my_DataView = new_ds.Tables[0].DefaultView;
                this.dataGridView1.DataSource = my_DataView;
                this.dataGridView1.ColumnHeadersVisible = false;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tespit girişi yapılacak cihaz bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Cihaz Bilgileri Yüklenemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void Listele1()
        {
            try
            {
                baglanti.Open();
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Error in connection ..." + ex.Message);
            }
            string sqlStr = "SELECT * FROM [donanim] Order By [id] Asc";
            adap = new OleDbDataAdapter(sqlStr, baglanti);
            //adapter = new OleDbDataAdapter("Select * from sehir", baglanti);
            DataTable doldur = new DataTable();
            try
            {
                adap.Fill(doldur);
            }
            catch (System.Exception)
            {
                return;
            }

            this.d_g_ListBox1.DisplayMember = "parca";
            this.baglanti.Close();

            if (doldur.Rows.Count > 0)
            {
                for (int i = 0; i < doldur.Rows.Count; i++)
                {
                    d_g_ListBox1.Items.Add(doldur.Rows[i][2].ToString());
                    a_p_ListBox.Items.Add(doldur.Rows[i][2].ToString());

                }
            }
        }


        public void d_g_parca_listbox()
        {
          dt =  baglan.SelectSorgusuCalistir("Select [Degisecek_Parcalar] From [arıza_kayıt] Where [Takip_Number]='" + takip.a_takip_num + "'");
          listBox1.DataSource = dt;
          listBox1.DisplayMember = "Degisecek_Parcalar";
          //string saglayici = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\kayit.mdb";
          //OleDbConnection baglanti;
          //OleDbDataAdapter verial;
          //DataSet veri;
          //string sorgu = "select müsteri_bilgileri from bilgiler";
          //baglanti = new OleDbConnection(saglayici);
          //verial = new OleDbDataAdapter(sorgu, baglanti);
          //veri = new DataSet();
          //verial.Fill(veri);
          //listBox1.DataSource = veri.Tables[0];
          //listBox1.DisplayMember = "müsteri_bilgileri"; 
        }


        
        private void arıza_tespit_Load(object sender, EventArgs e)
        {
            //dataGridView1.Columns["Takip_id"].Visible = false;
            a_takip_number.Focus();
            a_t_sebebi.Text = "Lütfen açıklamanızı belirtiniz !!!";
            a_takip_number.Text = takip.a_takip_num;
            Verileri_getir();
            Listele1();
            d_g_parca_listbox();
            timer1.Start();
        }

        private void a_t_sebebi_MouseClick(object sender, MouseEventArgs e)
        {
            a_t_sebebi.Text = null;
        }

        private void diğer_text_MouseEnter(object sender, EventArgs e)
        {
            d_g_parca.Text = null;
        }

        private void d_g_ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            check_index = d_g_ListBox1.SelectedIndex;
            model_isim = d_g_ListBox1.SelectedItem.ToString();

            if (check_index == 0)
            {
                marka markalar = new marka();
                markalar.ShowDialog();
            }
            else if (check_index == 1)
            {
                marka markalar = new marka();
                markalar.ShowDialog();
            }
            if (d_g_ListBox1.SelectedIndex == 14)
            {
                d_g_parca.Text = "Lütfen diğer parçaları belirtiniz !!!";
                d_g_parca.Enabled = true;
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (arıza_tespit.fiyat_toplam >= 0)
            {
                fiyat.Text = arıza_tespit.urun_toplam_f.ToString();
            }
        }

        private void arızalı_parca_kayıt()
        {
            if (a_t_sebebi.Text == "")
            {
                errorProvider1.SetError(a_t_sebebi, "Boş Geçilemez !!!");
            }
            else if (a_p_ListBox.SelectedIndex == -1)
            {
                errorProvider1.SetError(a_p_ListBox, "Boş Geçilemez !!!");
            }
            else if (d_g_ListBox1.SelectedIndex == -1)
            {
                errorProvider1.SetError(d_g_ListBox1, "Boş Geçilemez !!!");
            }
            else
            {
                
                if (a_diger_text.Text == "" & d_g_parca.Text == "")
                {
                    parca_diger = "Diğer parça girişi yapılmamış !!!";
                    parca_degisen = "Değişen farklı parça girişi yapılmamış !!!";
                }
                else
                {
                    parca_diger = a_diger_text.Text;
                    parca_degisen = d_g_parca.Text;
                }

                sonuc = MessageBox.Show(takip.a_takip_num + " " + "Numaralı Cihazin Arıza Bilgileri Sistem Giriliyor, Onaylıyor musunuz ?", "Müşteri Yeni Kayıt", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);
                try
                {
                    if (sonuc == DialogResult.Yes)
                    {
                        int count = baglan.InsertveUpdateSorgusuCalistir("insert into [arıza_bilgi] ([Takip_Number],[T_Giris_Tarih], [Arızalı_Parca],[a_p_diger],[Arıza_Nedeni],[D_Diger_Parca],[Toplam_Ücret],[Takip_id]) Values('" + takip.a_takip_num + "','" + a_t_dateTime.Value.ToString() + "', '" + a_p_ListBox.SelectedItem.ToString() + "','" + parca_diger + "','" + a_t_sebebi.Text + "','" + parca_degisen + "','" + arıza_tespit.urun_toplam_f  + "','" + Convert.ToInt32(takip.a_takip_id) + "')");

                        MessageBox.Show(takip.a_takip_num + " " + "Takip numaralı cihazın, arıza tespit bilgileri sisteme girişi yapıldı !!!", "Arıza Tespit Bilgileri Girişi !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        pasif();
                        try
                        {
                            baglan.InsertveUpdateSorgusuCalistir("Update [takip] Set [Arıza_Tespit]=True Where [Takip_Number]=" + takip.a_takip_num);
                            takip arıza = (takip)Application.OpenForms["takip"];
                            arıza.arıza_tespit_tablo();
                            arıza.odeme_tablo();

                            if (arıza.a_t_dataGrid.Rows[0].Cells["id"].Value == null)
                            {
                                arıza.a_t_arama_GroupBox.Enabled = false;
                                arıza.group_c_tespit.Enabled = false;
                            }
                        }
                        catch(Exception ex)
                        {
                            MessageBox.Show(takip.a_takip_num + " " + "Numaralı cihazin arıza onayı true yapılırken hata oluştu... Hata Bilgisi" + " " + ex, "Güncelleştirme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(takip.a_takip_num + " " + "Numaralı cihazin arıza kayıt bilgileri sisteme kayıt edilirken hata oluştu... Hata Bilgisi" + " " + ex, "Kayıt Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                }
            }
        }

        private void b_y_kaydet_Click(object sender, EventArgs e)
        {
            arızalı_parca_kayıt();
        }

        private void aktif()
        {
            b_t_kayit.Enabled = false;
            group_a_tespit.Enabled = true;
            groupBox5.Enabled = true;
            groupBox2.Enabled = true;
            b_y_kaydet.Enabled = true;
        }

        private void pasif()
        {
            group_a_tespit.Enabled = false;
            groupBox2.Enabled = false;
            groupBox5.Enabled = false;
            b_y_kaydet.Enabled = false;
            b_t_kayit.Enabled = false;
            islem_onay.Enabled = true;
        }

        private void b_t_kayit_Click(object sender, EventArgs e)
        {
            aktif();
        }

        private void a_p_ListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (a_p_ListBox.SelectedIndex == 14)
            {
                a_diger_text.Enabled = true;
                a_diger_text.Text = "Lütfen diğer parçaları belirtiniz !!!";
            }
        }

        private void islem_onay_Click(object sender, EventArgs e)
        {
            this.Close();
        }    
    }
}
