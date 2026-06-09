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

namespace Arıza_Takip_Otomasyonu
{
    public partial class düzenle : Form
    {
        public düzenle()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = veritabani.baglan();
        veritabani baglan = new veritabani();
        metotlar gonder = new metotlar();
        OleDbDataReader dr = null;
        OleDbDataAdapter adap = null;
        OleDbCommand sorgu = null;
        DialogResult sonuc;
        DataSet ds = null;
        DataTable dt = null;
        BindingSource bsource = new BindingSource();

        private void Verileri_getir()
        {
            try
            {
                ds = new DataSet();
                dt = new DataTable();

                dt = baglan.GetSorgu("Select [Takip_Number],[Cihaz_Adi],[Marka_Adi],[Modeli],[Seri_No],[Arıza],[Alınan_Parcalar],[Giris_Tarih],[Ek_Bilgi],[Son_Durum],[Müsteri_Notu],[Arıza_Tespit],[Cıkıs],[T_Eleman_Adi],[T_Eleman_Soyadi] from [takip] where [Takip_Number]=" + takip.id);
                ds.Tables.Add(dt);

                DataSet new_ds = baglan.FlipDataSet(ds); // Flip the DataSet
                DataView my_DataView = new_ds.Tables[0].DefaultView;
                this.dataGridView1.DataSource = my_DataView;
                this.dataGridView1.ColumnHeadersVisible = false;
                this.dataGridView3.DataSource = my_DataView;
                this.dataGridView3.ColumnHeadersVisible = false;


                ds = new DataSet();
                dt = new DataTable();

                dt = baglan.GetSorgu("Select [takip_number],[Tc_kimlik],[adı],[soyadi],[adres],[ilce],[semt],[il],[gsm_tel],[sabit_tel],[e_mail] from [müsteri] where [takip_number]=" + takip.id);
                ds.Tables.Add(dt);

                DataSet yeni_ds = baglan.FlipDataSet(ds); // Flip the DataSet
                DataView benim_DataView = yeni_ds.Tables[0].DefaultView;
                this.dataGridView2.DataSource = benim_DataView;
                this.dataGridView2.ColumnHeadersVisible = false;

            }
            catch(Exception ex)
            {
                MessageBox.Show("Müşteri bilgileri ve Cihaz takip bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Müşteri ve Cihaz Bilgileri Yüklenemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        public void arıza_bilgi()
        {
            try
            {
                baglanti.Open();
                sorgu = new OleDbCommand("Select * from arıza", baglanti);
                dr = sorgu.ExecuteReader();
                while (dr.Read())
                {
                    if (dr["Marka"].ToString() != "")
                    {
                        marka.Items.Add(dr["marka"].ToString());
                    }
                    arıza.Items.Add(dr["ariza_bilgi"].ToString());
                }
                dr.Close();
                sorgu.Dispose();

                sorgu = new OleDbCommand("Select * from cihaz", baglanti);
                dr = sorgu.ExecuteReader();
                while (dr.Read())
                {
                    cihaz.Items.Add(dr["tipi"].ToString());
                }
                sorgu.Dispose();
                dr.Close();
                baglanti.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Arıza bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Arıza Bilgileri Yüklenemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void düzenle_Load(object sender, EventArgs e)
        {
            splitContainer1.Panel1.Enabled = false;
            this.Text = takip.id + " " + "Takip Numaralı Cihaz Bilgileri";
            Verileri_getir();
            iller();
            cihaz_bilgi_getir();
            müsteri_bilgi_getir();
            arıza_bilgi();
           
        }

        private void cihaz_bilgi_getir()
        {
            try
            {
                baglanti.Open();
                sorgu = new OleDbCommand("Select * From [takip] Where [Takip_Number]=" + takip.id, baglanti);
                dr = sorgu.ExecuteReader();
                if (dr.Read() == true)
                {
                    marka.Text = dr["Marka_Adi"].ToString();
                    arıza.Text = dr["Arıza"].ToString();
                    modeli.Text = dr["Modeli"].ToString();
                    seri_number.Text = dr["Seri_No"].ToString();
                    alınan_parca.Text = dr["Alınan_Parcalar"].ToString();
                    musteri_notu.Text = dr["Müsteri_Notu"].ToString();
                    ek_bilgi.Text = dr["Ek_Bilgi"].ToString();
                    son_durum.Text = dr["Son_Durum"].ToString();
                }
                else
                {
                    modeli.Text = "Başarısız";

                }
                baglanti.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Cihaz bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Cihaz Bilgileri Yüklenemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void müsteri_bilgi_getir()
        {
            try
            {
                baglanti.Open();
                sorgu = new OleDbCommand("Select * From [müsteri] Where [takip_number]=" + takip.id, baglanti);
                dr = sorgu.ExecuteReader();
                if (dr.Read() == true)
                {
                    m_adi.Text = dr["adı"].ToString();
                    m_adres.Text = dr["adres"].ToString();
                    m_e_mail.Text = dr["e_mail"].ToString();
                    m_gsm_num.Text = dr["gsm_tel"].ToString();
                    m_sabit_num.Text = dr["sabit_tel"].ToString();
                    m_semt.Text = dr["semt"].ToString();
                    m_soyadi.Text = dr["soyadi"].ToString();
                    m_takip.Text = dr["takip_number"].ToString();
                    m_tc_kimlik.Text = dr["Tc_Kimlik"].ToString();
                    e_mail.Text = m_e_mail.Text;
                }
                else
                {
                    bilgilendirme.Text = "Sistem Hatası";

                }
                baglanti.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Müşteri bilgileri yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Müşteri Bilgileri Yüklenemedi !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }


        private void guncelle_Click(object sender, EventArgs e)
        {
            DialogResult sonuc;
            sonuc = MessageBox.Show("İşleme devam etmek istiyor musunuz ?", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            if (sonuc == DialogResult.Yes)
            {
                dt = new DataTable();
                dt= ds.Tables["takip"];
                this.dataGridView1.BindingContext[dt].EndCurrentEdit();
                this.adap.Update(dt);
                bilgilendirme.Visible = true;
                close.Visible = true;
                takip listele = (takip)Application.OpenForms["takip"];
                listele.liste_gun.Enabled = true;
                listele.liste_gun.Text = "Yenile";
            }
            else
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            takip listele = (takip)Application.OpenForms["takip"];
            listele.listele();
        }

        private void b_guncelle_Click(object sender, EventArgs e)
        {
            group_urundetay.Enabled = true;
            b_kaydet.Enabled = true;
            b_guncelle.Enabled = false;
        }

        private void bilgileri_kaydet()
        {
            if (cihaz.SelectedIndex == -1 || marka.SelectedIndex == -1 || arıza.SelectedIndex == -1 || modeli.Text == "" || seri_number.Text == "" || alınan_parca.Text == "" || musteri_notu.Text == "" || ek_bilgi.Text == "" || son_durum.Text == "")
            {
                errorProvider1.SetError(cihaz, "Boş Geçilemez !!!");
                errorProvider1.SetError(marka, "Boş Geçilemez !!!");
                errorProvider1.SetError(arıza, "Boş Geçilemez !!!");
                errorProvider1.SetError(modeli, "Boş Geçilemez !!!");
                errorProvider1.SetError(seri_number, "Boş Geçilemez !!!");
                errorProvider1.SetError(alınan_parca, "Boş Geçilemez !!!");
                errorProvider1.SetError(musteri_notu, "Boş Geçilemez !!!");
                errorProvider1.SetError(ek_bilgi, "Boş Geçilemez !!!");
                errorProvider1.SetError(son_durum, "Boş Geçilemez !!!");
            }
            else
            {

                try
                {
                    sonuc = MessageBox.Show(takip.id + " " +"Takip Numaralı Cihaz Bilgileri Değişikliğini Onaylıyor musunuz ?", "Cihaz Bilgileri Güncelleme", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

                    if (sonuc == DialogResult.Yes)
                    {
                        int count = baglan.InsertveUpdateSorgusuCalistir("Update [takip] Set [Cihaz_Adi]='" + cihaz.SelectedItem.ToString() + "',[Marka_Adi]= '" + marka.SelectedItem.ToString() + "', [Modeli]='" + modeli.Text + "', [Seri_No]='" + seri_number.Text + "', [Arıza]='" + arıza.SelectedItem.ToString() + "',[Alınan_Parcalar]= '" + alınan_parca.Text + "', [Ek_Bilgi]= '" + ek_bilgi.Text + "', [Son_Durum]= '" + son_durum.Text + "', [Müsteri_Notu]= '" + musteri_notu.Text + "' Where [Takip_Number]=" + takip.id + "");
                        MessageBox.Show(takip.id + " Takip numaralı cihaz bilgileri başarıyla güncellenmiştir " + " !!!", "Cihaz Bilgileri Güncelleme İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        Verileri_getir();
                        group_urundetay.Enabled = false;
                        b_kaydet.Enabled = false;
                        b_guncelle.Enabled = true;
                        bilgilendirme.Visible = true;
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Cihaz bilgileri güncellenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Cihaz Bilgileri Güncelleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                }
            }
        }

        private void b_kaydet_Click(object sender, EventArgs e)
        {
            bilgileri_kaydet();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                this.Text = takip.id + " " + "Takip Numaralı Cihaz Bilgileri";
            }
            else if (tabControl1.SelectedIndex == 1)
            {

                this.Text = takip.id + " " + "Takip Numaralı Müşteri Bilgileri";
            }
            else
            {
                this.Text = takip.id + " " + "Takip Numaralı Müşteri E-Mail Bilgilendirme";
            }
        }

        private void iller()
        {
            try
            {
            baglanti.Open();
            sorgu = new OleDbCommand("Select * from il", baglanti);
            dr = sorgu.ExecuteReader();
            while (dr.Read())
            {
                combo_iller.Items.Add(dr["iller"]);
            }
            sorgu.Dispose();
            dr.Close();
            baglanti.Close ();

            }
            catch(Exception ex)
            {
                MessageBox.Show("İller yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void ilçeler()
        {

            try
            {
                adap = new OleDbDataAdapter("Select * from ilceler Where ilce_id='" + combo_iller.SelectedIndex.ToString() + "'", baglanti);
                dt = new DataTable();
                adap.Fill(dt);
                combo_ilceler.DataSource = dt;
                combo_ilceler.DisplayMember = "ilce";
                combo_ilceler.ValueMember = "ilce_id";
                combo_ilceler.Enabled = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show("İlçeler yüklenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Yükleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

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


        private void musteri_guncelle()
        {

            if (m_adi.Text == "" || m_adres.Text == "" || m_e_mail.Text == "" || m_gsm_num.Text == "" || m_info.Text == "" || m_sabit_num.Text == "" || m_semt.Text == "" || m_soyadi.Text == "" || m_takip.Text == "" || m_tc_kimlik.Text == "" || combo_iller.SelectedIndex == -1 || combo_ilceler.SelectedIndex == -1)
            {
                errorProvider1.SetError(m_adi,"Boş Geçilemez !!!");
                errorProvider1.SetError(m_adres, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_e_mail, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_gsm_num, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_info, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_sabit_num, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_semt, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_soyadi, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_takip, "Boş Geçilemez !!!");
                errorProvider1.SetError(m_tc_kimlik, "Boş Geçilemez !!!");
                errorProvider1.SetError(combo_iller, "Boş Geçilemez !!!");
                errorProvider1.SetError(combo_ilceler, "Boş Geçilemez !!!");
            }
            else
            {
                try
                {

                    sonuc = MessageBox.Show(takip.id + " " +"Takip Numaralı Müşteri Bilgileri Değişikliğini Onaylıyor musunuz ?", "Müşteri Bilgileri Güncelleme", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);

                    if (sonuc == DialogResult.Yes)
                    {
                        int count = baglan.InsertveUpdateSorgusuCalistir("Update [müsteri] Set [Tc_Kimlik]='" + m_tc_kimlik.Text + "', [adı]='" + m_adi.Text + "', [soyadi]='" + m_soyadi.Text + "', [adres]='" + m_adres.Text + "', [ilce]='" + ((DataRowView)combo_ilceler.SelectedItem).Row["ilce"] + "', [semt]='" + m_semt.Text + "', [il]='" + combo_iller.SelectedItem.ToString() + "', [gsm_tel]='" + m_gsm_num.Text + "', [sabit_tel]='" + m_sabit_num.Text + "', [e_mail]='" + m_e_mail.Text + "' Where [takip_number]=" + takip.id + "");
                        MessageBox.Show(takip.id + " Takip numaralı müşteri bilgileri başarıyla güncellenmiştir " + " !!!", "Müşteri Bilgileri Güncelleme İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        Verileri_getir();
                        group_musteridetay.Enabled = false;
                        m_kaydet.Enabled = false;
                        m_guncelle.Enabled = true;
                        m_info.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Müşteri bilgileri güncellenirken sistemde hata oluştu !!! Hata Bilgisi " + ex, "Müşteri Bilgileri Güncelleme Hatası !!!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                }
            }
        }


        private void m_kaydet_Click(object sender, EventArgs e)
        {
            musteri_guncelle();
        }

        private void cihaz_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cihaz.SelectedIndex != -1)
            {
                marka.Enabled = true;

            }
        }

        private void marka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (marka.SelectedIndex != -1)
            {
                arıza.Enabled = true;

            }
        }

        private void m_kapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void m_guncelle_Click(object sender, EventArgs e)
        {
            group_musteridetay.Enabled = true;
            m_guncelle.Enabled = false;
            m_kaydet.Enabled = true;
            m_info.Visible = false;
        }

        private void combo_ilceler_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void e_button_gon_Click(object sender, EventArgs e)
        {
            if (e_konu.Text == "")
            {
                errorProvider1.SetError(e_konu, "Boş Geçilemez !!!");


            }
            else if (e_mesaj.Text == "")
            {
                errorProvider1.SetError(e_mesaj, "Boş Geçilemez !!!");
            }
            else
            {
                sonuc = MessageBox.Show("Müşteriye bilgilendirme E-Mail;i gönderiliyor !!!", "Onaylıyor musunuz ?", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                if (sonuc == DialogResult.OK)
                {
                    gonder.e_mail_gonder(e_mail.Text, e_konu.Text, e_mesaj.Text);
                    e_konu.Text = null;
                    e_mesaj.Text = null;
                    e_info.Visible = true;
                    e_info.Text = "E-Mail gönderme işlemi başarılı !!!";
                }
            }
        }

        private void e_button_sil_Click(object sender, EventArgs e)
        {
            e_konu.Text = null;
            e_mesaj.Text = null;
        }

        private void e_konu_TextChanged(object sender, EventArgs e)
        {
            if (e_konu.Text != "" || e_mesaj.Text != "")
            {
                if (e_konu.Text == "")
                {
                    e_button_gon.Enabled = false;
                }
                else if (e_mesaj.Text == "")
                {
                    e_button_gon.Enabled = false;
                }
                else
                {
                    e_button_gon.Enabled = false;
                }
                e_button_sil.Enabled = true;
                e_info.Visible = false;
            }
            else
            {
                e_button_sil.Enabled = false;

            }
        }

        private void e_mesaj_TextChanged(object sender, EventArgs e)
        {
            if (e_mesaj.Text != "" || e_konu.Text != "")
            {
                if (e_mesaj.Text == "")
                {
                    e_button_gon.Enabled = false;
                }
                else if (e_konu.Text == "")
                {
                    e_button_gon.Enabled = false;
                }
                else
                {
                    e_button_gon.Enabled = true;
                }
                e_info.Visible = false;
                e_button_sil.Enabled = true;
            }
            else
            {
                e_button_sil.Enabled = false;
            }
            
        }

        private void m_e_kapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cihaz_sil()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                sonuc = MessageBox.Show(takip.id + " " + "Takip numaralı cihaz bilgileri siliniyor, onaylıyor musunuz ?", "Cihaz Silme Onayı !!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);

                if (sonuc == DialogResult.Yes)
                {
                    try
                    {
                        sorgu = new OleDbCommand("Delete From [takip] Where [Takip_Number]=?", baglanti);
                        sorgu.Parameters.AddWithValue("?", takip.id);
                        baglanti.Open();
                        sorgu.ExecuteNonQuery();
                        sorgu.Dispose();
                        baglanti.Close();
                        baglanti.Dispose();
                        MessageBox.Show("Silme işlemi başarıyla gerçekleştirildi...", "İşlem Başarılı !!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        takip listele = (takip)Application.OpenForms["takip"];
                        listele.listele();
                        this.Close();
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında hata oluştu... Hata Mesajı " + ex.Message, "Cihaz Silme Onayı", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    }
                }
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            cihaz_sil();
        }
    }
}
