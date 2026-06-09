using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace Arıza_Takip_Otomasyonu
{
    class metotlar
    {
        public bool e_mail_gonder(string p_eposta, string konu, string icerik)
        {
            MailMessage ePosta = new MailMessage();
            ePosta.From = new MailAddress("iletisim@okanduzgun.com");
            ePosta.To.Add(p_eposta);
            //ePosta.Attachments.Add(new Attachment(@"C:\deneme.txt"));
            ePosta.Subject = konu;
            ePosta.Body = icerik;
            SmtpClient smtp = new SmtpClient();
            smtp.Credentials = new System.Net.NetworkCredential("o116206078d@gmail.com", "99403541");
            smtp.Port = 587;
            smtp.Host = "smtp.gmail.com";
            smtp.EnableSsl = true;
            object userState = ePosta;
            bool kontrol = true;
            try
            {
                smtp.SendAsync(ePosta, (object)ePosta); 
            }
            catch (SmtpException ex)
            {
                kontrol = false;
                System.Windows.Forms.MessageBox.Show("E-Mail gönderilemedi. Hata Bilgisi: " + ex.Message, "Mail Gönderme Hatasi");
            }
            return kontrol;
        }

        public void GetIp(string konu)
        {
            try
            {
                var strHostName = "";
                strHostName = Dns.GetHostName();
                IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);
                var addr = ipEntry.AddressList;
                string deneme = addr[2].ToString();
                DateTime zaman = DateTime.Now;
                e_mail_gonder("iletisim@okanduzgun.com" + " " ,konu, "Sisteme" + " " + deneme + " " + "numaralı ip adresinden" + " " + zaman + " " + "tarihinde giriş yapıldı...");
            }
            catch
            {


            }
        }

        public string IlkHarfleriBuyut(string metin)
        {
            System.Globalization.CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Globalization.TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(metin);
        }

    }
}
