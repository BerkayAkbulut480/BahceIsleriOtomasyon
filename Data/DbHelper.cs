using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Data
{
    public static class DbHelper
    {
        // Yerel SQL Server kurulumu farklıysa "Server=.;" kısmını
        // "Server=.\SQLEXPRESS;" şeklinde güncelleyebilirsiniz.
        public static string ConnectionString { get; set; } =
            @"Server=.;Database=BahceIsleriDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static void HandleSqlException(SqlException ex, string islemAdi = "İşlem")
        {
            string mesaj;

            if (ex.Number == 547)
            {
                if (ex.Message.IndexOf("DELETE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    ex.Message.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    mesaj = "Bu kayıt başka tablolarla (örneğin siparişler veya ürünler) ilişkili olduğu için silinemez.\n\n" +
                            "Silme işlemi yapabilmek için önce bu kayda bağlı diğer kayıtları silmeli veya güncellemelisiniz.";
                }
                else
                {
                    mesaj = "Girilen değer veritabanı kurallarına uymuyor (örneğin negatif fiyat/stok, sıfır adet veya geçersiz indirim oranı).";
                }
            }
            else if (ex.Number == 2627 || ex.Number == 2601)
            {
                mesaj = "Bu kayıt veritabanında zaten mevcut. Aynı benzersiz değer tekrar eklenemez.";
            }
            else if (ex.Number == -1 || ex.Number == 2 || ex.Number == 53 || ex.Number == 4060)
            {
                mesaj = "SQL Server veritabanına bağlanılamadı.\nLütfen DbHelper.cs dosyasındaki Server adını (örn: .\\SQLEXPRESS) kontrol edin.";
            }
            else
            {
                mesaj = $"{islemAdi} sırasında bir veritabanı hatası oluştu:\n{ex.Message}";
            }

            MessageBox.Show(mesaj, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
