using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace Arıza_Takip_Otomasyonu
{
    public partial class takip : Form
    {
        public takip()
        {
            InitializeComponent();
        }
        metotlar fonksiyon = new metotlar();
        veritabani calıştır = new veritabani();
        OleDbConnection baglanti = veritabani.baglan();
        OleDbCommand sorgu = null;
        OleDbDataReader dr = null;
        OleDbDataAdapter adap = null;
        DataTable doldur = null;
        public static string id = null;
        public static string a_takip_num = null;
        public static string a_takip_id = null;
        int kontrol = 0;
        string takip_id = null;
        int takip_number = 0;
        DialogResult sonuc;

        private void cıkıs_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                if (msg.WParam.ToInt32() == (int)Keys.Escape)
                {
                    Close();
                }
                else
                {
                    return base.ProcessCmdKey(ref msg, keyData);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Key Overrided Events Error:" + ex.Message);
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        
        private void takip_FormClosing(object sender, FormClosingEventArgs e)
        {

            sonuc = MessageBox.Show("Programdan çıkmak istediğinize emin misiniz ?", "Onayınız Bekleniyor !!!", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);

            if (sonuc == DialogResult.Yes)
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }

        }


        public void listele()
        {
            doldur = new DataTable();
            doldur = calıştır.SelectSorgusuCalistir("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Giris_Tarih] from [takip] Order By [id] Desc");
            dataGridView1.DataSource = doldur;
            grid_ozellikler();
        }

        public void bilgi_getir()
        {
            
            sorgu = new OleDbCommand("Select * from giris where yetki=@yetki" , baglanti);
            sorgu.Parameters.AddWithValue("@yetki", giris.kul_adi);
            dr = sorgu.ExecuteReader();
            if (dr.HasRows)
            {
                if (dr.Read() == true)
                {
                    ad.Text = dr["adı"].ToString();
                    soyad.Text = dr["soyadi"].ToString();
                    yetki.Text = dr["yetki"].ToString();
                    per_number.Text = dr["yetki_number"].ToString();
                    tc_kimlik.Text = dr["tc_kimlik"].ToString();
                    tarih.Text = dr["son_giris"].ToString();
                }
            }
            sorgu.Dispose();
            dr.Close();
           
        }

        public void giris_güncelle()
        {
            sorgu = new OleDbCommand("Update giris set son_giris=@giris where yetki=@yetki", baglanti);
            sorgu.Parameters.AddWithValue("@giris",DateTime.Now.ToString());
            sorgu.Parameters.AddWithValue("@yetki",giris.kul_adi);
            sorgu.ExecuteNonQuery();
            sorgu.Dispose();
        }

        public void arıza_bilgi()
        {
            combo_arıza.Text = "Birini Seçiniz !!!";
            sorgu = new OleDbCommand("Select * from arıza", baglanti);
            dr = sorgu.ExecuteReader();
                while (dr.Read())
                {
                    if (dr["Marka"].ToString() != "")
                    {
                        marka.Items.Add(dr["marka"].ToString());
                    }
                    combo_arıza.Items.Add(dr["ariza_bilgi"]);
                    arıza.Items.Add(dr["ariza_bilgi"].ToString());
                    //a_t_parca_combo.Items.Add(dr["ariza_bilgi"]);
                }
                dr.Close();
                sorgu.Dispose();

                sorgu = new OleDbCommand("Select * from cihaz",baglanti);
                dr = sorgu.ExecuteReader();
                while (dr.Read())
                {
                    cihaz.Items.Add(dr["tipi"].ToString());
                }
                sorgu.Dispose();
                dr.Close();
        }

      
        private void takip_Load(object sender, EventArgs e)
        {
            timer1.Start();
            baglanti.Open();
            ad.Text = giris.kul_adi;
            listele();
            iller();
            bilgi_getir();
            giris_güncelle();
            arıza_bilgi();
            liste_gun.Enabled = false;
            baglanti.Close();
            if (dataGridView1.Rows[0].Cells["id"].Value != null)
            {
                düzelt.Enabled = true;
                dataGridView1.Enabled = true;
                combo_arıza.Enabled = true;
            }
        }
        private void grid_ozellikler()
        {
            dataGridView1.Columns["id"].Width = 40;
            dataGridView1.Columns["Cihaz_Adi"].Width = 81;
            dataGridView1.Columns["Marka_Adi"].Width = 80;
            //dataGridView1.Columns["Takip_id"].Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void düzelt_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows[0].Cells["id"].Value != null)
            {
                id = dataGridView1.CurrentRow.Cells["Takip_Number"].Value.ToString();
                düzenle update = new düzenle();
                update.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seçili Cihaz Bulunamadı...", "Bilgilerinizi Kontrol Ediniz", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void liste_gun_Click_1(object sender, EventArgs e)
        {
            listele();
            combo_arıza.SelectedIndex = -1;
            comboBox_marka.SelectedIndex = -1;
            comboBox_model.SelectedIndex = -1;
            liste_gun.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //listele();
        }

        private void yeniKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void kayıtAramaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            kayıt form1 = new kayıt();
            form1.ShowDialog();
        }

        private void combo_arıza_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo_arıza.SelectedIndex != -1)
            {
                OleDbConnection baglan = new OleDbConnection(@"Provider=Microsoft.jet.OleDb.4.0; Data Source=" + Directory.GetCurrentDirectory() + @"\veritabani.mdb");
                baglan.Open();
                sorgu = new OleDbCommand("Select Takip_Number,Cihaz_Adi,Marka_Adi,Modeli,Seri_No,Arıza,Giris_Tarih from takip Where Arıza=@arıza Order By id Desc", baglan);
                sorgu.Parameters.AddWithValue("@arıza", combo_arıza.SelectedItem.ToString());
                dr = sorgu.ExecuteReader();
                if (dr.Read() == true)
                {
                    sorgu = new OleDbCommand("Select id,Takip_Number,Cihaz_Adi,Marka_Adi,Modeli,Seri_No,Arıza,Giris_Tarih from takip Where Arıza=@arıza order by id Asc", baglan);
                    sorgu.Parameters.AddWithValue("@arıza", combo_arıza.SelectedItem.ToString());
                    OleDbDataAdapter adapter = new OleDbDataAdapter();
                    adapter.SelectCommand = sorgu;
                    DataTable doldur = new DataTable();
                    adapter.Fill(doldur);
                    dataGridView1.DataSource = doldur;
                    grid_ozellikler();
                    liste_gun.Enabled = true;
                    liste_gun.Text = "Listele";
                }
                else
                {
                    MessageBox.Show("Seçilen arıza türüne dair kayıt bulunamadı !!! ", "Arıza kaydı listeleme !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    liste_gun.Enabled = false;
                    listele();
                    combo_arıza.SelectedIndex = -1;
                }
                dr.Close();
                baglan.Dispose();
                baglan.Close();
            }
        }

        private void perKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            per_kayıt personel = new per_kayıt();
            personel.ShowDialog();
        }

        private void arama_TextChanged(object sender, EventArgs e)
        {
            per_kayıt düzenle = (per_kayıt)Application.OpenForms["per_kayıt"];
            
        }

        private void personelGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            per_gun guncelle = new per_gun();
            guncelle.ShowDialog();
        }

        private void müşteriGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mus_gun m_guncelle = new mus_gun();
            m_guncelle.ShowDialog();
        }

        private void yeni_giris()
        {
                if (modeli.Text == "" || seri_number.Text == "" || ek_bilgi.Text == "" || arıza.SelectedIndex == -1 || cihaz.SelectedIndex == -1 || marka.SelectedIndex == -1 || alınan_parca .Text == "" || musteri_notu .Text == "")
                {
                    errorProvider1.SetError(modeli, "Boş Geçilemez !!!");
                    errorProvider1.SetError(seri_number, "Boş Geçilemez !!!");
                    errorProvider1.SetError(ek_bilgi, "Boş Geçilemez !!!");
                    errorProvider1.SetError(cihaz, "Seçim yapılmadı !!!");
                    errorProvider1.SetError(marka, "Seçim yapılmadı !!!");
                    errorProvider1.SetError(arıza, "Seçim yapılmadı !!!");
                    errorProvider1.SetError(alınan_parca, "Seçim yapılmadı !!!");
                    errorProvider1.SetError(musteri_notu, "Seçim yapılmadı !!!");
                }
                else
                {
            sonuc = MessageBox.Show("Cihaz Kayıt Bilgilerini Onaylıyor musunuz ?", "Yeni Ürün Girişi", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

            if (sonuc == DialogResult.Yes)
            {
                    Random rastege = new Random();
                    takip_number = rastege.Next(1, 99999999);
                    String son_durum = "Sisteme kayıt girişi yapıldı !!!";
                    DateTime giris_tarih = DateTime.Now;

                    try
                    {
                        int count =  calıştır.InsertveUpdateSorgusuCalistir(@"INSERT INTO [takip] ([Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Alınan_Parcalar],[Giris_Tarih],[Ek_Bilgi],[Son_Durum],[Müsteri_Notu],[T_Eleman_Adi],[T_Eleman_Soyadi]) VALUES ('" + takip_number + "','" + cihaz.Text + "','" + marka.Text + "','" + modeli.Text + "','" + seri_number.Text + "','" + arıza.Text + "','" + alınan_parca.Text + "','" + giris_tarih.ToString() +"','" + ek_bilgi.Text + "', '" + son_durum + "', '" + musteri_notu.Text + "','" + giris .per_adi + "','" + giris.per_soy + "')");
                        MessageBox.Show("Arızalı cihaz kaydı başarı ile girilmiştir, Takip numarası sistem tarafından verilmiş olup, lütfen müşteri bilgileriniz giriniz !!! ", "Kayıt İşlemi Başarılı !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        listele();
                        tabControl1.SelectedTab = musteri_bilgi;
                        groupBox4.Enabled = false;
                        b_y_kaydet.Enabled = false;
                        b_t_kayit.Enabled = false;
                        group_musteri.Enabled = true;
                        cıkıs_yap.Enabled = true;
                        m_takip.Text = takip_number.ToString();
                        takip_id = dataGridView1.CurrentRow.Cells["id"].Value.ToString();
                        y_k_bilgi.Visible = true;
                        y_k_bilgi.Text = "Müşteri Bilgilerinin Girilmesi Bekleniyor !!!";
                        cıkıs.Enabled = false;
                    }
                    catch (Exception hata)
                    {
                        MessageBox.Show("Arızalı cihaz kayıt işlemi gerçekleştirilirken, sisteminde hata oluştu !!! " + hata.Message, "Ürün Kayıt İşlemi Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
              }
           }
        }

        private void b_y_kaydet_Click(object sender, EventArgs e)
        {
                yeni_giris();
        }

        private void tekrar_kayit()
        {
            b_y_kaydet.Enabled = true;
            groupBox4.Enabled = true;
            alınan_parca.Text = null;
            cihaz.SelectedIndex = -1;
            marka.SelectedIndex = -1;
            arıza.SelectedIndex = -1;
            b_t_kayit.Enabled = false;
            y_k_bilgi.Visible = false;
            

            modeli.Text = null;
            seri_number.Text = null;
            alınan_parca.Text = null;
            musteri_notu.Text = null;
            ek_bilgi.Text = null;
            m_adi.Text = null;
            m_adres.Text = null;
            m_e_mail.Text = null;
            m_gsm_num.Text = null;
            m_sabit_num.Text = null;
            m_semt.Text = null;
            m_soyadi.Text = null;
            m_takip.Text = null;
            m_tc_kimlik.Text = null;
            combo_iller.SelectedIndex = -1;
            combo_ilceler.SelectedIndex = -1;
        }

        private void temiz()
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox)
                    if (c.Text != "")
                        c.Text = "";
            }
        }


        private void b_t_kayit_Click(object sender, EventArgs e)
        {
            tekrar_kayit();
        }

        private void iller()
        {
            sorgu = new OleDbCommand("Select * from il", baglanti);
            dr = sorgu.ExecuteReader();
            while (dr.Read())
            {
               combo_iller.Items.Add(dr["iller"]);
            }
            sorgu.Dispose();
        }

        private void musteri_kayit()
        {
            if (m_adi.Text == "" || m_adres.Text == "" || m_e_mail.Text == "" || m_gsm_num.Text == "" || m_sabit_num.Text == "" || m_soyadi.Text == "" || m_takip.Text == "" || m_tc_kimlik.Text == "" || combo_ilceler.SelectedIndex == -1|| m_semt.Text == "" || combo_iller.SelectedIndex == -1)
            {
                errorProvider1.SetError(m_adi, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_adres, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_e_mail, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_gsm_num, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_sabit_num, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_soyadi, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_takip, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_tc_kimlik, "Boş Geçilemez !!!");

                errorProvider1.SetError(m_semt, "Boş Geçilemez !!!");
                errorProvider1.SetError(combo_ilceler, "Boş Geçilemez !!!");
                errorProvider1.SetError(combo_iller, "Boş Geçilemez !!!");
            }
            else
            {
                sonuc = MessageBox.Show("Müşteri Bilgilerini Onaylıyor musunuz ?", "Müşteri Yeni Kayıt", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

                if (sonuc == DialogResult.Yes)
                {
                    int count = calıştır.InsertveUpdateSorgusuCalistir(@"INSERT INTO [müsteri] ([takip_number],[Tc_Kimlik],[adı],[soyadi],[adres],[ilce],[semt],[il],[gsm_tel],[sabit_tel],[e_mail],[takip_id])
        VALUES ('" + m_takip.Text + "','" + m_tc_kimlik.Text + "','" + m_adi.Text + "', '" + m_soyadi.Text + "','" + m_adres.Text + "','" + ((DataRowView)combo_ilceler.SelectedItem).Row["ilce"] + "','" + m_semt.Text + "','" + combo_iller.SelectedItem.ToString() + "','" + m_gsm_num.Text + "', '" + m_sabit_num.Text + "','" + m_e_mail.Text + "','" + takip_id + "')");
                    group_musteri.Enabled = false;
                    cıkıs_yap.Enabled = false;
                    b_t_kayit.Enabled = true;
                    y_k_bilgi.Text = takip_number + " " + "Takip numaralı ürüne ait müşteri bilgileri sisteme kaydedildi !!!";
                    MessageBox.Show("Müşteri Bilgileri Sisteme Kaydedildi...", "Kayıt İşlemi Başarılı !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    tabControl1.SelectedTab = yeni_kayit;
                    takip_id = null;
                    cıkıs.Enabled = true;
                    if (dataGridView1.Rows[0].Cells["id"].Value != null)
                    {
                        düzelt.Enabled = true;
                        dataGridView1.Enabled = true;
                        combo_arıza.Enabled = true;
                    }

                }
            }
        }

        private void musteri_kaydet_Click(object sender, EventArgs e)
        {
            musteri_kayit();
        }

        private void muster_ynei_kaydet()
        {
            group_musteri.Enabled = true;
        }


        private void musteri_y_kaydet_Click(object sender, EventArgs e)
        {
            muster_ynei_kaydet();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            saat.Text = string.Format("{00:HH:mm:ss dd MMMM yyyy}", DateTime.Now);
        }

        private void ilçeler()
        {
            adap = new OleDbDataAdapter("Select * from ilceler Where ilce_id='" + combo_iller.SelectedIndex.ToString()  + "'", baglanti);
            doldur = new DataTable();
            adap.Fill(doldur);
            combo_ilceler.DataSource = doldur;
            combo_ilceler.DisplayMember = "ilce";
            combo_ilceler.ValueMember = "ilce_id";
            combo_ilceler.Enabled = true;
        }

        private void combo_iller_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                combo_ilceler.Enabled = true;
                ilçeler();
                baglanti.Close();
            }
        }

        private void cihaz_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cihaz.SelectedIndex != -1)
            {
                marka.Enabled = true;
                modeli.Enabled = true;
                seri_number.Enabled = true;
                alınan_parca.Enabled = true;
                musteri_notu.Enabled = true;
                ek_bilgi.Enabled = true;
            }
        }

        private void marka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (marka.SelectedIndex != -1)
            {
                arıza.Enabled = true;
            }
        }

        private void modeli_TextChanged(object sender, EventArgs e)
        {

        }

        public void arıza_tespit_tablo()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                DataTable doldur = new DataTable();
                doldur = calıştır.SelectSorgusuCalistir("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza_Tespit] From [takip] Where [Arıza_Tespit]=false Order By [id] Desc");
                a_t_dataGrid.DataSource = doldur;
                //a_t_dataGrid.Columns["Takip_id"].Visible = false;
                a_t_dataGrid.Columns["Cihaz_Adi"].Width = 80;
                a_t_dataGrid.Columns["id"].Width = 45;
                a_t_dataGrid.Columns["Marka_Adi"].Width = 75;
                a_t_dataGrid.Columns["Modeli"].Width = 60;
                a_t_dataGrid.Columns["Seri_No"].Width = 60;
                a_t_dataGrid.Columns["Arıza_Tespit"].Width = 80;
            }
            
        }

        public void odeme_tablo()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                DataTable doldur = new DataTable();
                doldur = calıştır.SelectSorgusuCalistir("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza_Tespit] From [takip] Where [Arıza_Tespit]=true and [Ödeme_Durum]=false Order By [id] Desc");
                odeme_dataGrid.DataSource = doldur;
                odeme_dataGrid.Columns["Cihaz_Adi"].Width = 80;
                odeme_dataGrid.Columns["id"].Width = 45;
                odeme_dataGrid.Columns["Marka_Adi"].Width = 75;
                odeme_dataGrid.Columns["Seri_No"].Width = 60;
                odeme_dataGrid.Columns["Modeli"].Width = 60;
                odeme_dataGrid.Columns["Seri_No"].Width = 60;
                odeme_dataGrid.Columns["Arıza_Tespit"].Width = 80;
            }
        }

        public void cıkıs_tablo()
        {

            if (baglanti.State == ConnectionState.Closed)
            {
                DataTable doldur = new DataTable();
                doldur = calıştır.SelectSorgusuCalistir("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Ödeme_Durum] From [takip] Where [Arıza_Tespit]=true And [Ödeme_Durum]=true And Cıkıs=False Order By [id] Desc");
                cıkıs_dataGrid.DataSource = doldur;
                cıkıs_dataGrid.Columns["Cihaz_Adi"].Width = 80;
                cıkıs_dataGrid.Columns["id"].Width = 45;
                cıkıs_dataGrid.Columns["Marka_Adi"].Width = 75;
                cıkıs_dataGrid.Columns["Seri_No"].Width = 60;
                cıkıs_dataGrid.Columns["Modeli"].Width = 60;
                cıkıs_dataGrid.Columns["Seri_No"].Width = 60;
                cıkıs_dataGrid.Columns["Ödeme_Durum"].Width = 80;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
            {
                panel_ayar.Enabled = false;
                a_t_arama.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                arıza_tespit_tablo();
                if (a_t_dataGrid.Rows[0].Cells["id"].Value != null)
                {
                    a_t_arama_GroupBox.Enabled = true;
                    group_c_tespit.Enabled = true;
                    //a_t_dataGrid.Columns["Takip_id"].Visible = false;
                }
            }
            else if (tabControl1.SelectedIndex == 0)
            {
                panel_ayar.Enabled = false;

            }
            else if (tabControl1.SelectedIndex == 1)
            {
                panel_ayar.Enabled = false;

            }
            else if (tabControl1.SelectedIndex == 3)
            {
                panel_ayar.Enabled = false;
                txt_odeme.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                odeme_tablo();

                if (odeme_dataGrid.Rows[0].Cells["id"].Value != null)
                {
                    groupBox7.Enabled = true;
                    groupBox9.Enabled = true;
                }

            }
            else if (tabControl1.SelectedIndex == 4)
            {
                panel_ayar.Enabled = false;
                txt_cıkıs.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                cıkıs_tablo();

                if (cıkıs_dataGrid.Rows[0].Cells["id"].Value != null)
                {
                    groupBox10.Enabled = true;
                    groupBox12.Enabled = true;
                    cıkıs_dataGrid.Enabled = true;
                }
            }
            else if (tabControl1.SelectedIndex == 5)
            {
                panel_ayar.Enabled = false;
                arama_doldur();
            }
            else if (tabControl1.SelectedIndex == 6)
            {
                panel_ayar.Enabled = false;
                //onay onayla = (onay)Application.OpenForms["onay"];
                //onayla.ShowDialog();
                onay onayla = new onay();
                onayla.ShowDialog();
            }
        }

        private void a_t_dataGrid_SelectionChanged(object sender, EventArgs e)
        {
            //a_takip_num = a_t_dataGrid.CurrentRow.Cells["Takip_Number"].Value.ToString();
        }

        private void a_p_giris_onay()
        {
            int count = calıştır.InsertveUpdateSorgusuCalistir("Update [takip] set [arıza_tespit]=True Where [Takip_Number]=" + a_takip_num);
        }


        //private void arızalı_parca_kayıt()
        //{
        //    if (a_t_sebebi.Text == "")
        //    {
        //        errorProvider1.SetError(a_t_sebebi,"Boş Geçilemez !!!");
        //    }
        //    else if (a_t_parca_combo.SelectedIndex == -1)
        //    {
        //        errorProvider1.SetError(a_t_parca_combo, "Boş Geçilemez !!!");
        //    }
        //    else
        //    {
        //        sonuc = MessageBox.Show("Müşteri Bilgilerini Onaylıyor musunuz ?", "Müşteri Yeni Kayıt", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

        //        if (sonuc == DialogResult.Yes)
        //        {
        //            int count = calıştır.InsertveUpdateSorgusuCalistir("Insert into [arıza_kayıt] ([Takip_Number],[T_Giris_Tarih], [Arızalı_Parca], [Arıza_Sebeb],[Takip_id]) Values('" + a_takip_number.Text + "','" + a_t_dateTime.Value.ToString() + "','" + a_t_parca_combo.SelectedItem.ToString() + "','" + a_t_sebebi.Text + "','" + a_t_takip_id + "')");
        //            MessageBox.Show(a_takip_num + " " + "Takip numaralı cihazın, arıza tespit bilgileri sisteme girişi yapıldı !!!", "Arıza Tespit Bilgileri Girişi !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //            a_p_giris_onay();
        //            group_a_tespit.Enabled = false;
        //            a_t_button2.Enabled = false;
        //            a_t_y_button1.Enabled = true;
        //            arıza_tespit_tablo();
        //        }
        //    }
        //}

        private void a_t_button2_Click(object sender, EventArgs e)
        {
            a_takip_num = a_t_dataGrid.CurrentRow.Cells["Takip_Number"].Value.ToString();
            a_takip_id = a_t_dataGrid.CurrentRow.Cells["id"].Value.ToString();
            arıza_tespit tespit_islem = new arıza_tespit();
            tespit_islem.ShowDialog();
        }

       
        private void arıza_t_arama()
        {
            if (a_t_arama.Text != "")
            {
                try
                {
                    baglanti.Open();
                    sorgu = new OleDbCommand("Select Takip_Number,Seri_No from takip Where (Takip_Number=? or Seri_No=?)", baglanti);
                    sorgu.Parameters.AddWithValue("?", a_t_arama.Text);
                    sorgu.Parameters.AddWithValue("?", a_t_arama.Text);
                    dr = sorgu.ExecuteReader();
                    if (dr.Read() == true)
                    {
                        sorgu = new OleDbCommand("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza_Tespit] From [takip]                 Where ([Seri_No]=? or [Takip_Number]=?)", baglanti);
                        sorgu.Parameters.AddWithValue("?", a_t_arama.Text);
                        sorgu.Parameters.AddWithValue("?", a_t_arama.Text);
                        adap = new OleDbDataAdapter();
                        adap.SelectCommand = sorgu;
                        doldur = new DataTable();
                        adap.Fill(doldur);
                        a_t_dataGrid.DataSource = doldur;
                        adap.Dispose();
                    }
                    else
                    {
                        MessageBox.Show("Aranılan sorguya ait cihaz bulunamadı !!!", "Arızalı Cihaz Bulunamadı !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                        a_t_arama.Text = null;
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kursiyer Araması sorgulanırken hata oluştu !!! Hata Bilgisi " + ex, "Arama Sorgulama Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                sorgu.Dispose();
                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Lütfen Cihaz Takip Numarasını Giriniz !!! ", "Arama Sorgulama Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                a_t_arama.Text = null;
                a_t_takip.Checked = false;
                a_t_seri.Checked = false;
            }
        }

        private void a_t_arat_radio_CheckedChanged(object sender, EventArgs e)
        {
            
            
        }

        private void a_t_arama_TextChanged(object sender, EventArgs e)
        {
            if (a_t_arama.Text == "")
            {
                a_t_takip.Checked = false;
                a_t_seri.Checked = false;
            }
        }

        private void a_t_arat_radio_Click(object sender, EventArgs e)
        {
            if (int.TryParse(a_t_arama.Text, out kontrol))
            {
                arıza_t_arama();
            }

            else
            {
                MessageBox.Show("Aranacak değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                a_t_arama.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                a_t_takip.Checked = false;
            }
        }

        private void a_t_aras_radio_Click(object sender, EventArgs e)
        {
            if (int.TryParse(a_t_arama.Text, out kontrol))
            {
                arıza_t_arama();
            }
            else
            {
                MessageBox.Show("Aranacak değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                a_t_arama.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                a_t_seri.Checked = false;
            }
        }

        private void a_t_arama_MouseClick(object sender, MouseEventArgs e)
        {
            a_t_arama.Text = null;
        }

        private void takip_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void odeme_seri_Click(object sender, EventArgs e)
        {
            if (int.TryParse(a_t_arama.Text, out kontrol))
            {
                arıza_t_arama();
            }
            else
            {
                MessageBox.Show("Aranacak değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                txt_odeme.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                odeme_seri.Checked = false;
            }
        }

        private void odeme_takip_Click(object sender, EventArgs e)
        {
            if (int.TryParse(a_t_arama.Text, out kontrol))
            {
                arıza_t_arama();
            }

            else
            {
                MessageBox.Show("Aranacak değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                txt_odeme.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                odeme_takip.Checked = false;
            }
        }

        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {
            txt_odeme.Text = null;
        }

        private void btn_odeme_Click(object sender, EventArgs e)
        {
            a_takip_num = odeme_dataGrid.CurrentRow.Cells["Takip_Number"].Value.ToString();
            a_takip_id = odeme_dataGrid.CurrentRow.Cells["id"].Value.ToString();
            odeme_onay odeme_islem = new odeme_onay();
            odeme_islem.ShowDialog();
        }

        private void btn_cıkıs_is_Click(object sender, EventArgs e)
        {
            a_takip_num = cıkıs_dataGrid.CurrentRow.Cells["Takip_Number"].Value.ToString();
            a_takip_id = cıkıs_dataGrid.CurrentRow.Cells["id"].Value.ToString();
            //cikis_islem cikis_is = (cikis_islem)Application.OpenForms["cikis_islem"];
            //cikis_is.ShowDialog();
            cikis_islem cık = new cikis_islem();
            cık.ShowDialog();
            
        }

        private void cıkıs_takip_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txt_cıkıs.Text, out kontrol))
            {
                arıza_t_arama();
            }

            else
            {
                MessageBox.Show("Aranacak değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                txt_cıkıs.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                cıkıs_takip.Checked = false;
            }
        }

        private void cıkıs_seri_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txt_cıkıs.Text, out kontrol))
            {
                arıza_t_arama();
            }
            else
            {
                MessageBox.Show("Aranacak değer alfebetik harflerden oluşamaz !!!", "Numaranızı kontrol ediniz !!!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                txt_cıkıs.Text = "Takip Numarası veya Seri Numarası Giriniz !!!";
                cıkıs_seri.Checked = false;
            }
        }

        private void txt_cıkıs_MouseClick(object sender, MouseEventArgs e)
        {
            txt_cıkıs.Text = null;
        }

        private void takip_arama()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                string aranan = txt_arama.Text;
                doldur = calıştır.GetSorgu("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Giris_Tarih] From [takip] Where [Takip_Number] like '" + aranan + "%'");
                dataGridView1.DataSource = doldur;
                sorgu.Dispose();
                baglanti.Close();
                baglanti.Dispose();
            }
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            if (txt_arama.Text == "")
            {
                radio_model.Checked = false;
                radio_seri.Checked = false;
                radio_takip.Checked = false;
                radio_tc.Checked = false;
                groupBox16.Enabled = false;
                listele();
                if (dataGridView1.Rows[0].Cells["id"].Value == null)
                {
                    düzelt.Enabled = false;
                }
            }
            else
            {
                if (radio_takip.Checked == true)
                {
                    takip_arama();
                }
                else if (radio_seri.Checked == true)
                {
                    seri_arama();
                }
                else if (radio_tc.Checked == true)
                {
                    tc_arama();
                }
                else
                {
                    model_arama();
                }
            }
        }

        private void radio_takip_CheckedChanged(object sender, EventArgs e)
        {
            if (radio_takip.Checked == true)
            {
                comboBox_marka.SelectedIndex = -1;
                comboBox_model.SelectedIndex = -1;
                txt_arama.Text = null;
                groupBox16.Enabled = true;
                txt_arama.Focus();
            }
        }

        private void seri_arama()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                string aranan = txt_arama.Text;
                doldur = calıştır.GetSorgu("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Giris_Tarih] From [takip] Where [Seri_No] like '" + aranan + "%'");
                dataGridView1.DataSource = doldur;
                sorgu.Dispose();
                baglanti.Close();
                baglanti.Dispose();
            }
        }

        private void radio_seri_CheckedChanged(object sender, EventArgs e)
        {
            if (radio_seri.Checked == true)
            {
                comboBox_marka.SelectedIndex = -1;
                comboBox_model.SelectedIndex = -1;
                txt_arama.Text = null;
                txt_arama.Focus();
                groupBox16.Enabled = true;
            }
        }

        private void model_arama()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti = veritabani.baglan();
                string aranan = txt_arama.Text;
                doldur = calıştır.GetSorgu("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Giris_Tarih] From [takip] Where [Modeli] like '" + aranan + "%'");
                dataGridView1.DataSource = doldur;
                sorgu.Dispose();
                baglanti.Close();
                baglanti.Dispose();
            }
        }

        private void radio_model_CheckedChanged(object sender, EventArgs e)
        {
            if (radio_model.Checked == true)
            {
                comboBox_marka.SelectedIndex = -1;
                comboBox_model.SelectedIndex = -1;
                txt_arama.Text = null;
                groupBox16.Enabled = true;
                txt_arama.Focus();
            }
        }

        private void tc_arama()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                string aranan = txt_arama.Text;
                doldur = calıştır.GetSorgu("Select takip.id,takip.Takip_Number,takip.Cihaz_Adi,takip.Marka_Adi,takip.Modeli,takip.Seri_No,takip.Arıza,takip.Giris_Tarih From takip INNER JOIN müsteri ON takip.Takip_Number = müsteri.takip_number Where [müsteri.Tc_Kimlik] like '" + aranan + "%'");
                dataGridView1.DataSource = doldur;
                sorgu.Dispose();
                baglanti.Close();
                baglanti.Dispose();
            }
        }

        private void radio_tc_CheckedChanged(object sender, EventArgs e)
        {
            if (radio_tc.Checked == true)
            {
                txt_arama.MaxLength = 11;
                txt_arama.Text = null;
                groupBox16.Enabled = true;
                txt_arama.Focus();
                comboBox_marka.SelectedIndex = -1;
                comboBox_model.SelectedIndex = -1;
            }
        }

        public void arama_doldur()
        {
            baglanti = veritabani.baglan();
            baglanti.Open();
            sorgu = new OleDbCommand("Select * from arıza", baglanti);
            dr = sorgu.ExecuteReader();
            while (dr.Read())
            {
                if (dr["Marka"].ToString() != "")
                {
                    comboBox_marka.Items.Add(dr["marka"].ToString());
                }
            }
            dr.Close();
            sorgu.Dispose();

            sorgu = new OleDbCommand("Select * from cihaz", baglanti);
            dr = sorgu.ExecuteReader();
            while (dr.Read())
            {
                comboBox_model.Items.Add(dr["tipi"].ToString());
            }
            sorgu.Dispose();
            dr.Close();
            baglanti.Close();
        }

        private void comboBox_model_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_model.SelectedIndex != -1)
            {
                radio_model.Checked = false;
                radio_seri.Checked = false;
                radio_takip.Checked = false;
                radio_tc.Checked = false;
                txt_arama.Text = null;
                groupBox16.Enabled = false;
                comboBox_marka.SelectedIndex = -1;
                OleDbConnection baglanti = veritabani.baglan();
                baglanti.Open();
                sorgu = new OleDbCommand("Select Takip_Number,Cihaz_Adi,Marka_Adi,Modeli,Seri_No,Arıza,Giris_Tarih from takip Where Cihaz_Adi=? Order By id Desc",baglanti);
                sorgu.Parameters.AddWithValue("?", comboBox_model.SelectedItem.ToString());
                dr = sorgu.ExecuteReader();
                if (dr.Read() == true)
                {
                    sorgu = new OleDbCommand("Select id,Takip_Number,Cihaz_Adi,Marka_Adi,Modeli,Seri_No,Arıza,Giris_Tarih from takip Where Cihaz_Adi=? order by id Desc", baglanti);
                    sorgu.Parameters.AddWithValue("?", comboBox_model.SelectedItem.ToString());
                    OleDbDataAdapter adapter = new OleDbDataAdapter();
                    adapter.SelectCommand = sorgu;
                    DataTable doldur = new DataTable();
                    adapter.Fill(doldur);
                    dataGridView1.DataSource = doldur;
                    grid_ozellikler();
                    liste_gun.Enabled = true;
                    liste_gun.Text = "Listele";
                }
                else
                {
                    MessageBox.Show("Seçilen cihaz türüne dair kayıt bulunamadı !!! ", "Cihaz kaydı listeleme !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    liste_gun.Enabled = false;
                    listele();
                    comboBox_model.SelectedIndex = -1;
                }
                sorgu.Dispose();
                dr.Close();
                baglanti.Close();
                baglanti.Dispose();
            }
        }

        private void comboBox_marka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_marka.SelectedIndex != -1)
            {
                radio_model.Checked = false;
                radio_seri.Checked = false;
                radio_takip.Checked = false;
                radio_tc.Checked = false;
                txt_arama.Text = null;
                groupBox16.Enabled = false;
                comboBox_model.SelectedIndex = -1;
                OleDbConnection baglanti = veritabani.baglan();
                baglanti.Open();
                sorgu = new OleDbCommand("Select [Marka_Adi] From [takip] Where [Marka_Adi]=?", baglanti);
                sorgu.Parameters.AddWithValue("?", comboBox_marka.SelectedItem.ToString());
                dr = sorgu.ExecuteReader();
                if (dr.Read() == true)
                {
                    sorgu = new OleDbCommand("Select [id],[Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Giris_Tarih] from [takip] Where [Marka_Adi]='" + comboBox_marka.SelectedItem.ToString() + "' Order By [id] Desc", baglanti);
                    OleDbDataAdapter adapter = new OleDbDataAdapter();
                    adapter.SelectCommand = sorgu;
                    DataTable doldur = new DataTable();
                    adapter.Fill(doldur);
                    dataGridView1.DataSource = doldur;
                    grid_ozellikler();
                    liste_gun.Enabled = true;
                    liste_gun.Text = "Listele";
                }
                else
                {
                    MessageBox.Show("Seçilen cihaz markasına dair kayıt bulunamadı !!! ", "Cihaz kaydı listeleme !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    liste_gun.Enabled = true;
                    comboBox_marka.SelectedIndex = -1;
                    listele();
                }
                sorgu.Dispose();
                baglanti.Close();
                baglanti.Dispose();
            }
        }

        private void sifre_degis()
        {
            if (txt_yeni.Text == "" || txt_tekrar.Text == "")
            {
                errorProvider1.SetError(txt_yeni, "Boş Geçilemez !!!");
                errorProvider1.SetError(txt_tekrar, "Boş Geçilemez !!!");
            }
            else
            {
                if (txt_yeni.Text.Length == 8 || txt_tekrar.Text.Length == 8)
                {
                    string yeni_sifre = txt_yeni.Text;
                   
                    MD5 sifrele = new MD5CryptoServiceProvider();
                    string son_sifreleme = Convert.ToBase64String(sifrele.ComputeHash(Encoding.UTF8.GetBytes(yeni_sifre)));

                    string uye_cift_sifreleme = son_sifreleme;
                    SHA1 cift_sifrele = new SHA1CryptoServiceProvider();
                    string uye_son_sifreleme = Convert.ToBase64String(cift_sifrele.ComputeHash(Encoding.UTF8.GetBytes(son_sifreleme)));

                        if (txt_yeni.Text == txt_tekrar.Text)
                        {
                            sonuc = MessageBox.Show("Şifreniz degiştiriliyor ?", "Şifre Değişikliği Onayı !!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

                            if (sonuc == DialogResult.Yes)
                            {
                                sorgu = new OleDbCommand("Update [giris] Set [pass]=? Where [yetki]=?", baglanti);
                                sorgu.Parameters.AddWithValue("?", uye_son_sifreleme);
                                sorgu.Parameters.AddWithValue("?", giris.kul_adi);
                                baglanti.Open();
                                sorgu.ExecuteNonQuery();
                                MessageBox.Show("Şifreniz Başarı ile degiştirildi !!!", "Sifre degiştirme başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                groupBox18.Enabled = false;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Girilen Şifreler biribiri ile tutuşmuyor !!!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                    sorgu.Dispose();
                    baglanti.Close();
                    baglanti.Dispose();
                }
                else
                {
                    MessageBox.Show("Mevcut Şifreniz 8 rakamdan az olamaz !!!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }

            }

        }

        private void degistir_Click(object sender, EventArgs e)
        {
            sifre_degis();
        }
    }
}
