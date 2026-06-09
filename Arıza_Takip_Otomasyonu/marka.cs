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
    public partial class marka : Form
    {
        public marka()
        {
            InitializeComponent();
        }

        OleDbConnection baglanti = veritabani.baglan();
        veritabani baglan = new veritabani();
        metotlar gonder = new metotlar();
        OleDbDataReader dr = null;
        OleDbDataAdapter adap = null;
        OleDbCommand sorgu = null;
        DataTable doldur = null;
        DialogResult sonuc;
        int id = 0;
        
        public static string deger1 = null;
        public static string deger2 = null;
        public static string deger3 = null;
        public static string deger4 = null;
        public static string ozellik = null;
        public static string listbox = null;
        DataTable dt = null;

        private void parca_tablo()
        {
          doldur = new DataTable();
          doldur = baglan.SelectSorgusuCalistir("Select [Takip_Number],[Donanım],[Marka],[Platform],[Özellik],[Fiyat] from [arıza_kayıt] Where [Takip_Number]='" + takip.a_takip_num + "' And [Donanim_id]=" + arıza_tespit.check_index );
          dataGridView1.DataSource = doldur;
            dataGridView1.Columns["Takip_Number"].Width = 93;
            dataGridView1.Columns["Marka"].Width = 70;
            dataGridView1.Columns["Donanım"].Width = 70;
            dataGridView1.Columns["Özellik"].Width = 110;
            dataGridView1.Columns["Fiyat"].Width = 60;
            dataGridView1.Columns["Platform"].Width = 90;

            if (dataGridView1.Rows[0].Cells["Takip_Number"].Value != null)
            {
                groupBox3.Text = takip.a_takip_num + " " + "Takip numaralı cihaz için seçiminiz !!! ";
                groupBox3.Enabled = false;
                groupBox1.Enabled = false;
                secim_sil.Enabled = true;
            }
            else
            {
                groupBox3.Text = takip.a_takip_num + " " + "Takip numaralı cihaz için parca seçimi yapılmamış !!! ";
                groupBox3.Enabled = false;
                groupBox1.Enabled = true;
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
                comboBox4.SelectedIndex = -1;
            }
        }

        private void parca_isimleri()
        {
            comboBox2.Items.Clear();
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                try
                {
                    sorgu = new OleDbCommand("Select parca from donanim Where parca_id=? Order By id Asc", baglanti);
                    sorgu.Parameters.AddWithValue("?", arıza_tespit.check_index.ToString());
                    adap = new OleDbDataAdapter();
                    adap.SelectCommand = sorgu;
                    dt = new DataTable();
                    adap.Fill(dt);
                    comboBox5.DataSource = dt;
                    comboBox5.DisplayMember = "parca";
                    //comboBox5.ValueMember = "parca_id";
                    comboBox1.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Socket bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                baglanti.Close();
            }

        }

        public void combo1()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();

                sorgu = new OleDbCommand("Select * from [ana_marka] Where parca_id=? Order By id ASC", baglanti);
                sorgu.Parameters.AddWithValue("?", comboBox5.SelectedIndex.ToString());
                dr = sorgu.ExecuteReader();
                while (dr.Read() == true)
                {
                    if (dr["marka"].ToString() != "")
                    {
                        comboBox1.Items.Add(dr["marka"].ToString());
                    }
                }

                dr.Close();
                sorgu.Dispose();
                baglanti.Close();

            }
        }

        private void platform()
        {
            comboBox2.Items.Clear();
            if (baglanti.State == ConnectionState.Closed)
            {
                comboBox3.Items.Clear();
                baglanti.Open();
                try
                {
                    sorgu = new OleDbCommand("Select * from ana_platform Where plat_id=? Order By id ASC", baglanti);
                    sorgu.Parameters.AddWithValue("?",comboBox1.SelectedIndex);
                    dr = sorgu.ExecuteReader();
                    while (dr.Read() == true)
                    {
                        comboBox2.Items.Add(dr["platform"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Platform bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                baglanti.Close();
            }

        }

        private void combo2()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                try
                {
                    sorgu = new OleDbCommand("Select * from ana_platform Where plat_id='" + comboBox1.SelectedIndex.ToString() + "' Order By id DESC", baglanti);
                    adap = new OleDbDataAdapter();
                    adap.SelectCommand = sorgu;
                    dt = new DataTable();
                    adap.Fill(dt);
                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "platform";
                    comboBox2.ValueMember = "plat_id";
                    comboBox2.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Socket bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                baglanti.Close();
            }

        }

        private void islemci()
        {
            baglanti.Open();
            sorgu = new OleDbCommand("Select * from ana_işlemci", baglanti);
            dr = sorgu.ExecuteReader();
            while (dr.Read() == true)
            {
                comboBox1.Items.Add(dr["islemci"].ToString());
            }
            baglanti.Close();
        }

       
        private void marka_Load(object sender, EventArgs e)
        {
            parca_isimleri();
            parca_tablo();

            if (arıza_tespit.check_index == 0)
            {
                combo1();
                comboBox1.Enabled = true;
            }
            else if (arıza_tespit.check_index == 1)
            {

                label2.Text = "Model";
                label6.Text = "Teknoloji";
                comboBox4.Visible = false;
                label8.Visible = false;
                label9.Visible = false;
                islemci();
            }
            MessageBox.Show(arıza_tespit.check_index.ToString());
            this.Text = arıza_tespit.model_isim;
        }


        private void islem_cesit()
        {
            baglanti.Open();
            sorgu = new OleDbCommand("Select * from ana_islem_cesit Where cesit_id=? Order by id Asc", baglanti);
            sorgu.Parameters.AddWithValue("?", comboBox1.SelectedIndex);
            dr = sorgu.ExecuteReader();
            while (dr.Read() == true)
            {
                comboBox2.Items.Add(dr["cesit"].ToString());
                comboBox3.Enabled = true;
            }
            baglanti.Close();
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            id = comboBox1.SelectedIndex;

            if (arıza_tespit.check_index == 0)
            {
                platform();
                comboBox2.Enabled = true;
               
            }
            else if (arıza_tespit.check_index == 1)
            {
                comboBox2.Items.Clear();
                islem_cesit();
                comboBox2.Enabled = true;
                
            }
            comboBox4.Items.Clear();
        }

        private void socket()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                comboBox3.Items.Clear();
                baglanti.Open();
                try
                {
                    sorgu = new OleDbCommand("Select * from [ana_socket] Where [marka]=? and [socket_id]=? Order By id Asc", baglanti);
                    sorgu.Parameters.AddWithValue("?", comboBox1.SelectedItem);
                    sorgu.Parameters.AddWithValue("?", comboBox2.SelectedIndex);
                    dr = sorgu.ExecuteReader();
                    while (dr.Read() == true)
                    {
                            comboBox3.Items.Add(dr["socket"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Socket bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                baglanti.Close();
            }

        }

        
      //  ((DataRowView)comboBox3.SelectedItem).Row["soket"].ToString()
        private void Chipset()
        {
            if (baglanti.State == ConnectionState.Closed)
            {

                baglanti.Open();

                try
                {
                    sorgu = new OleDbCommand("Select * from [ana_cipset] Where [marka]=? and [socket]=? and [chipset_id]=? Order By id ASC", baglanti);

                    sorgu.Parameters.AddWithValue("?", comboBox1.SelectedItem);
                    sorgu.Parameters.AddWithValue("?", comboBox3.SelectedItem);
                    sorgu.Parameters.AddWithValue("?", comboBox3.SelectedIndex);

                    dr = sorgu.ExecuteReader();
                    comboBox4.Items.Clear();
                    while (dr.Read() == true)
                    {
                        
                        comboBox4.Items.Add(dr["chipset"].ToString());

                    }
                    comboBox4.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Chipset bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                //try
                //{
                //    sorgu = new OleDbCommand("Select * from [ana_cipset] Where [marka]=? and [socket]=? and [chipset_id]=?", baglanti);

                //    sorgu.Parameters.AddWithValue("?", comboBox1.SelectedItem);
                //    sorgu.Parameters.AddWithValue("?", comboBox3.SelectedItem);
                //    sorgu.Parameters.AddWithValue("?", comboBox3.SelectedIndex);

                //    adap = new OleDbDataAdapter();
                //    adap.SelectCommand = sorgu;
                //    dt = new DataTable();
                //    adap.Fill(dt);
                //    comboBox4.DataSource = dt;
                //    comboBox4.DisplayMember = "chipset";
                //    comboBox4.ValueMember = "chipset_id";
                //    comboBox4.Enabled = true;
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show("Socket bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //}

                baglanti.Close();
            }

        }


        private void Chipset_amd()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                try
                {
                    sorgu = new OleDbCommand("Select * from [ana_cipset_amd] Where marka=? [chipset_id]='" + comboBox3.SelectedIndex.ToString() + "'", baglanti);
                    sorgu.Parameters.AddWithValue("?", comboBox1.SelectedItem.ToString());
                    adap = new OleDbDataAdapter();
                    adap.SelectCommand = sorgu;
                    dt = new DataTable();
                    adap.Fill(dt);
                    comboBox4.DataSource = dt;
                    comboBox4.DisplayMember = "chipset";
                    comboBox4.ValueMember = "chipset_id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Socket bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                baglanti.Close();
            }

        }

        private void islemci_tekno()
        {
            comboBox3.Items.Clear();
            baglanti.Open();
            sorgu = new OleDbCommand("Select * From [ana_islem_tekno] Where [tekno_isim]=? and [tekno_id]=?", baglanti);
            sorgu.Parameters.AddWithValue("?",comboBox1.SelectedItem);
            sorgu.Parameters.AddWithValue("?", comboBox2.SelectedIndex);
            dr = sorgu.ExecuteReader();
            while (dr.Read() == true )
            {
                comboBox3.Items.Add(dr["tekno"].ToString());
            }

            baglanti.Close();
        
        }

        private void islemci_fiyat_hesapla()
        {
            try
            {
                baglanti.Open();
                sorgu = new OleDbCommand("Select * From ana_islem_tekno Where tekno_isim=? and fiyat_id=? and tekno=? ", baglanti);
                sorgu.Parameters.AddWithValue("?", comboBox1.SelectedItem.ToString());
                sorgu.Parameters.AddWithValue("?", comboBox3.SelectedIndex.ToString());
                sorgu.Parameters.AddWithValue("?", comboBox3.SelectedItem.ToString());
                dr = sorgu.ExecuteReader();
                
                if (dr.Read() == true)
                {
                    arıza_tespit.fiyat_toplam = Convert.ToInt32(dr["fiyat"]);
                    sonuc = MessageBox.Show("Ürününüzün Fiyati" + " " +  arıza_tespit.fiyat_toplam + " " + "TL dir !!!" + " " +"İşleme devam etmek istiyor musunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    if (sonuc == DialogResult.Yes)
                    {
                        groupBox2.Enabled = true;
                        fiyat_hesap.Enabled = false;
                        islem_onay.Enabled = true;

                        donanim.Text = arıza_tespit.model_isim;
                        lbl_marka.Text = comboBox1.SelectedItem.ToString();
                        lbl_model.Text = comboBox2.SelectedItem.ToString();
                        lbl_tekno.Text = comboBox3.SelectedItem.ToString();
                        lbl_fiyat.Text = arıza_tespit.fiyat_toplam.ToString();

                        listbox = arıza_tespit.model_isim;
                        ozellik = comboBox3.SelectedItem.ToString();
                        groupBox2.Text = "İşleminiz tamamlandı !!!";
                    }
                    else
                    {
                        baglanti.Close();
                        sonuc = MessageBox.Show("İşlemi sonlandırmak istiyor musunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        if (sonuc == DialogResult.Yes)
                        {
                            this.Close();
                        }
                        else
                        {
                            comboBox1.SelectedIndex = -1;
                            comboBox2.SelectedIndex = -1;
                            comboBox3.SelectedIndex = -1;
                            fiyat_hesap.Enabled = false;
                            groupBox2.Enabled = false;

                        }

                    }
                }
                else
                {
                    MessageBox.Show("Ürün fiyat işlemi sırasında hata oluştu,Lütfen tekrar deneyiniz... " ,"Bilgilendirme !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }



        private void anakart_fiyat_hesapla()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                {
                    baglanti.Open();
                    sorgu = new OleDbCommand("Select * From ana_cipset Where marka=? and fiyat_id=? and socket=? and chipset=? ", baglanti);
                    sorgu.Parameters.AddWithValue("?", comboBox1.SelectedItem.ToString());
                    sorgu.Parameters.AddWithValue("?", comboBox4.SelectedIndex.ToString());
                    sorgu.Parameters.AddWithValue("?", comboBox3.SelectedItem.ToString());
                    sorgu.Parameters.AddWithValue("?", comboBox4.SelectedItem.ToString());
                    dr = sorgu.ExecuteReader();
                    if (dr.Read() == true)
                    {
                        arıza_tespit.fiyat_toplam = Convert.ToInt32(dr["fiyat"]);

                        sonuc = MessageBox.Show("Ürününüzün Fiyati" + " " + arıza_tespit.fiyat_toplam.ToString() + " " + "TL dir !!!" + " " + "İşleme devam etmek istiyor musunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        if (sonuc == DialogResult.Yes)
                        {
                            groupBox2.Enabled = true;
                            fiyat_hesap.Enabled = false;
                            islem_onay.Enabled = true;

                            donanim.Text = arıza_tespit.model_isim;
                            lbl_marka.Text = comboBox1.SelectedItem.ToString();
                            lbl_model.Text = comboBox2.SelectedItem.ToString();
                            lbl_tekno.Text = comboBox3.SelectedItem.ToString();
                            lbl_fiyat.Text = arıza_tespit.fiyat_toplam.ToString();

                            //listbox = "Donanım :" + " " + arıza_tespit.model_isim + ";" + " " + "Marka :" + " " + comboBox1.SelectedItem.ToString() + ";" + " " + "Socket :" + " " + comboBox3.SelectedItem.ToString() + ";" + " " + "Chipset :" + " " + comboBox4.SelectedItem.ToString();

                            listbox = arıza_tespit.model_isim;
                            ozellik = comboBox3.SelectedItem.ToString() + ";" + " " + " " + comboBox4.SelectedItem.ToString();
                            groupBox2.Text = "İşleminiz tamamlandı !!!";
                        }
                        else
                        {
                            sonuc = MessageBox.Show("İşlemi sonlandırmak istiyor musunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            if (sonuc == DialogResult.Yes)
                            {
                                this.Close();
                            }
                            else
                            {
                                comboBox1.SelectedIndex = -1;
                                comboBox2.SelectedIndex = -1;
                                comboBox3.SelectedIndex = -1;
                                fiyat_hesap.Enabled = false;
                                groupBox2.Enabled = false;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error");
                    }

                    baglanti.Close();

                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (arıza_tespit.check_index == 0)
            {
               
                socket();
                comboBox3.Enabled = true;
                comboBox4.Items.Clear();
            }
            else if (arıza_tespit.check_index == 1)
            {
                islemci_tekno();
                comboBox4.Visible = false;
                label8.Visible = false;
                label9.Visible = false;
                //label10.Text = comboBox3.SelectedItem.ToString();
            }

            
        }

      
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (arıza_tespit.check_index == 0)
            {
                Chipset();

            }
            else if (arıza_tespit.check_index == 1)
            {
              

            }
        }

        private void comboBox3_DropDownClosed(object sender, EventArgs e)
        {
            fiyat_hesap.Enabled = true;
        }

        private void fiyat_hesap_Click(object sender, EventArgs e)
        {
            if (arıza_tespit.check_index == 0)
            {
                anakart_fiyat_hesapla();  
            }
            else if (arıza_tespit.check_index == 1)
            {
                islemci_fiyat_hesapla();

            }
        }

        private void arıza_parca_kayıt()
        {

            try
            {
                baglan.InsertveUpdateSorgusuCalistir("insert into [arıza_kayıt] (Takip_Number,Donanim_id,Donanım,Marka,Platform,Özellik,Degisecek_Parcalar,Fiyat,Takip_id) Values('" + takip.a_takip_num + "','" + arıza_tespit.check_index + "','" + arıza_tespit.model_isim + "','" + comboBox1.SelectedItem.ToString() + "','" + comboBox2.SelectedItem.ToString() + "','" + ozellik + "','" + arıza_tespit.model_isim + "','" + arıza_tespit.fiyat_toplam + "','" + Convert.ToInt32(takip.a_takip_id) + "')");
                secim_sil.Enabled = true;
                arıza_tespit yenile = (arıza_tespit)Application.OpenForms["arıza_tespit"];
                yenile.d_g_parca_listbox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata" + ex);

            }
        }


        private void islem_onay_Click(object sender, EventArgs e)
        {
            if (arıza_tespit.check_index == 0)
            {
                arıza_parca_kayıt();
                parca_tablo();

            }
            else if (arıza_tespit.check_index == 1)
            {
                arıza_parca_kayıt();
                parca_tablo();
            }
            MessageBox.Show(comboBox1.SelectedItem.ToString() + " " + "Markalı" + ";" + " " + comboBox2.SelectedItem.ToString() + " " + "Model" + ";" + " " + comboBox3.SelectedItem.ToString() + " " + "Teknolojili ürün onay işleminiz başarıyla tamamlanmıştır... Arıza kayıt işleminize kaldıgınız yerden devam edebilirsiniz... " , "Bilgilendirme !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            islem_onay.Enabled = false;
        }

        private void marka_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (arıza_tespit.check_index == 0)
            {
                arıza_tespit.urun_toplam_f += arıza_tespit.fiyat_toplam;
                arıza_tespit düzenle = (arıza_tespit)Application.OpenForms["arıza_tespit"];
                düzenle.fiyat.Text = arıza_tespit.urun_toplam_f.ToString() + " " + "TL";
            }
            else if (arıza_tespit.check_index == 1)
            {
                arıza_tespit.urun_toplam_f += arıza_tespit.fiyat_toplam;
                arıza_tespit düzenle = (arıza_tespit)Application.OpenForms["arıza_tespit"];
                düzenle.fiyat.Text = arıza_tespit.urun_toplam_f.ToString();
            }
        }

        private void kapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void kayıt_sil()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                {
                    baglanti.Open();
                    sorgu = new OleDbCommand("Delete From [arıza_kayıt] Where [Takip_Number]=? And [Donanim_id]=?", baglanti);
                    sorgu.Parameters.AddWithValue("?", takip.a_takip_num);
                    sorgu.Parameters.AddWithValue("?", arıza_tespit.check_index);
                    sorgu.ExecuteNonQuery();
                    sorgu.Dispose();
                    baglanti.Close();
                    parca_tablo();
                    MessageBox.Show("Cihaz parça silme işlemi başarıyla gerçekleştirildi... Yeni parça seçimi yapabilirsiniz..." , "Kayıt silme işlemi başarılı !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    secim_sil.Enabled = false;
                    arıza_tespit yenile = (arıza_tespit)Application.OpenForms["arıza_tespit"];
                    yenile.d_g_parca_listbox();
                    baglanti.Close();
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Seçilen parça silme işlemi sırasında hata oluştu... Hata Mesajı" + " " + ex, "Bilgilendirme !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }


        private void secim_sil_Click(object sender, EventArgs e)
        {
            sonuc = MessageBox.Show(takip.a_takip_num + " " + "Takip numaralı cihaza ait seçilen parça işlemi silinecektir ?", "İşlemi Onaylıyor musunuz ?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (sonuc == DialogResult.Yes)
            {
                kayıt_sil();
            }
        }
    }
}
