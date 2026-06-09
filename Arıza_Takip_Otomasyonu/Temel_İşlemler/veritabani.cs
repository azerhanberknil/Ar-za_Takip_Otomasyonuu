using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows;
using System.Globalization;

namespace Arıza_Takip_Otomasyonu
{
    class veritabani
    {

        OleDbConnection baglanti = veritabani.baglan();

        public static OleDbConnection baglan()
        {
            return new OleDbConnection(@"Provider=Microsoft.jet.OLEDB.4.0; Data Source=" + Directory.GetCurrentDirectory() + @"\veritabani.mdb");
        }

        public bool DataReaderSorgusuCalistir(string sSorgu)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand(sSorgu, baglanti);
                OleDbDataReader dr = komut.ExecuteReader();
                bool durum = true ;
                return durum;
            }
            else
                return false;
        }


        public string ExecuteScalarSorgusuCalistir(string sSorgu)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand(sSorgu, baglanti);
                string ad = komut.ExecuteScalar().ToString();
                komut.Dispose();
                baglanti.Close();
                return ad;
            }
            else
                return null;
        }

        public DataTable SelectSorgusuCalistir(string sSorgu)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                OleDbDataAdapter adap = new OleDbDataAdapter(sSorgu, baglanti);
                adap.SelectCommand.ExecuteNonQuery();
                DataTable dt = new DataTable();
                adap.Fill(dt);
                baglanti.Close();
                return dt;
            }
            else
                return null;
        }

        public int InsertveUpdateSorgusuCalistir(string sorgu)
        {

            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
                OleDbCommand com = new OleDbCommand(sorgu, baglanti);
                com.CommandType = CommandType.Text;
                int rowcount = com.ExecuteNonQuery();
                com.Dispose();
                baglanti.Close();
                return rowcount;
            }
            else
                return 0;
        }



        public DataTable GetSorgu(string sqlsorgu)
        {
           
          
            DataTable table = new DataTable();
            OleDbDataAdapter adap = new OleDbDataAdapter(sqlsorgu, baglanti);
            adap.Fill(table);
         

            //table.TableName = "sehir";

            //table.Columns.Add("Name", typeof(string));
            //table.Columns.Add("Price", typeof(string));
            //table.Columns.Add("Country", typeof(string));

            //table.Rows.Add(new object[] { "Mohamad", "1700", "Egypt" });
            //table.Rows.Add(new object[] { "Tarek", "550", "Syria" });
            //table.Rows.Add(new object[] { "Gamal", "762", "Saudi Arabia" });
            //table.AcceptChanges();

            return table;
        }

        public DataSet FlipDataSet(DataSet my_DataSet)
        {
            DataSet ds = new DataSet();

            foreach (DataTable dt in my_DataSet.Tables)
            {
                DataTable table = new DataTable();

                for (int i = 0; i <= dt.Rows.Count; i++)
                {
                    table.Columns.Add((i.ToString()));
                    
                }
                DataRow r;
                for (int k = 0; k < dt.Columns.Count; k++)
                {
                    r = table.NewRow();
                    r[0] = dt.Columns[k].ToString();
                    for (int j = 1; j <= dt.Rows.Count; j++)
                        r[j] = dt.Rows[j - 1][k];
                    table.Rows.Add(r);
                }

                ds.Tables.Add(table);
            }

            return ds;
        }

    }
}
