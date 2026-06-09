using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Arıza_Takip_Otomasyonu
{
    public partial class per_kayıt : Form
    {
        public per_kayıt()
        {
            InitializeComponent();
        }

        private void per_kayıt_Load(object sender, EventArgs e)
        {
            k_yetki.Text = "Birini Seçiniz !!!";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ad.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ad.Text == "" || soyad .Text =="" || yetki_num.Text== "" || tc_kimlik .Text =="" || gsm.Text == "" || sabit.Text == "" || email.Text == "" || adres.Text == "" || k_yetki.SelectedIndex== -1)
            {
                errorProvider1.SetError(ad, "Boş Geçilemez !!!");
                errorProvider1.SetError(soyad, "Boş Geçilemez !!!");
                errorProvider1.SetError(yetki_num, "Boş Geçilemez !!!");
                errorProvider1.SetError(tc_kimlik, "Boş Geçilemez !!!");
                errorProvider1.SetError(k_yetki, "Boş Geçilemez !!!");
                errorProvider1.SetError(gsm, "Boş Geçilemez !!!");
                errorProvider1.SetError(sabit, "Boş Geçilemez !!!");
                errorProvider1.SetError(email, "Boş Geçilemez !!!");
                errorProvider1.SetError(adres, "Boş Geçilemez !!!");
            }
        }

        private void tc_kimlik_TextChanged(object sender, EventArgs e)
        {
           
        }

    }
}
