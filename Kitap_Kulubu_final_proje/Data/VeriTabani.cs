using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Kitap_Kulubu_final_proje.Models;

namespace Kitap_Kulubu_final_proje.Data
{
    public class VeriTabani
    {
        private readonly string _baglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=KitapKulubuDB;Trusted_Connection=True;";

        public SqlConnection BaglantiAl()
        {
            return new SqlConnection(_baglantiCumlesi);
        }

        // 1. Tüm Eserleri (15 kitap) Veritabanından Çekme (Polimorfik Liste)
        public List<Eser> EserleriGetir(string arama = "")
        {
            var liste = new List<Eser>();

            using (SqlConnection conn = BaglantiAl())
            {
                conn.Open();
                string sorgu = @"
                    SELECT EserId, Baslik, Tur, SayfaSayisi, EkBilgi 
                    FROM Eserler
                    WHERE Baslik LIKE @arama OR Tur LIKE @arama
                    ORDER BY EserId";

                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@arama", "%" + arama + "%");

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int id = Convert.ToInt32(dr["EserId"]);
                            string baslik = dr["Baslik"].ToString();
                            string tur = dr["Tur"].ToString();
                            int sayfa = Convert.ToInt32(dr["SayfaSayisi"]);
                            int ekBilgi = Convert.ToInt32(dr["EkBilgi"]);

                            Eser eser;
                            if (tur == "Roman")
                                eser = new Roman(baslik, sayfa, ekBilgi);
                            else if (tur == "Hikaye")
                                eser = new Hikaye(baslik, sayfa, ekBilgi);
                            else
                                eser = new SiirKitabi(baslik, sayfa, ekBilgi);

                            eser.Id = id;
                            liste.Add(eser);
                        }
                    }
                }
            }

            return liste;
        }

        // 2. Yeni Kitap Ekleme (Parametreli Sorgu)
        public void EserEkle(string baslik, string tur, int sayfaSayisi, int ekBilgi)
        {
            using (SqlConnection conn = BaglantiAl())
            {
                conn.Open();
                string sorgu = @"INSERT INTO Eserler (Baslik, Tur, SayfaSayisi, EkBilgi) 
                                 VALUES (@baslik, @tur, @sayfa, @ek)";
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@baslik", baslik);
                    cmd.Parameters.AddWithValue("@tur", tur);
                    cmd.Parameters.AddWithValue("@sayfa", sayfaSayisi);
                    cmd.Parameters.AddWithValue("@ek", ekBilgi);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 3. Kitap Güncelleme
        public void EserGuncelle(int id, string baslik, string tur, int sayfaSayisi, int ekBilgi)
        {
            using (SqlConnection conn = BaglantiAl())
            {
                conn.Open();
                string sorgu = @"UPDATE Eserler 
                                 SET Baslik = @baslik, Tur = @tur, SayfaSayisi = @sayfa, EkBilgi = @ek 
                                 WHERE EserId = @id";
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@baslik", baslik);
                    cmd.Parameters.AddWithValue("@tur", tur);
                    cmd.Parameters.AddWithValue("@sayfa", sayfaSayisi);
                    cmd.Parameters.AddWithValue("@ek", ekBilgi);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 4. Kitap Silme
        public void EserSil(int id)
        {
            using (SqlConnection conn = BaglantiAl())
            {
                conn.Open();
                string sorgu = "DELETE FROM Eserler WHERE EserId = @id";
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 5. Üyeleri Getirme (6 Üye)
        public DataTable UyeleriGetir()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = BaglantiAl())
            {
                string sorgu = "SELECT UyeId, Ad, Eposta, KatilimTarihi FROM Uyeler ORDER BY UyeId";
                using (SqlDataAdapter da = new SqlDataAdapter(sorgu, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // 6. Yeni Üye Ekleme
        public void UyeEkle(Uye uye)
        {
            using (SqlConnection conn = BaglantiAl())
            {
                conn.Open();
                string sorgu = "INSERT INTO Uyeler (Ad, Eposta, KatilimTarihi) VALUES (@ad, @eposta, @tarih)";
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", uye.Ad);
                    cmd.Parameters.AddWithValue("@eposta", (object)uye.Eposta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tarih", uye.KatilimTarihi);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 7. Üye Silme
        public void UyeSil(int uyeId)
        {
            using (SqlConnection conn = BaglantiAl())
            {
                conn.Open();
                string sorgu = "DELETE FROM Uyeler WHERE UyeId = @id";
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@id", uyeId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}