using System;
using System.Data;
using System.Data.SqlClient;

namespace Kitap_Kulubu_final_proje.Data
{
    public class VeriTabani
    {
        private readonly string _baglantiDizesi;

        // Varsayılan kurucu
        public VeriTabani()
        {
            _baglantiDizesi = @"Server=.\SQLEXPRESS;Database=KitapKulubuDB;Trusted_Connection=True;";
        }

        // Aşırı yüklenmiş (overload) kurucu
        public VeriTabani(string baglantiDizesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
                throw new ArgumentException("Bağlantı dizesi boş olamaz.");

            _baglantiDizesi = baglantiDizesi;
        }

        public SqlConnection BaglantiAl()
        {
            var baglanti = new SqlConnection(_baglantiDizesi);
            baglanti.Open();
            return baglanti;
        }

        public DataTable ExecuteQuery(string sorgu, params SqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAl())
            using (var komut = new SqlCommand(sorgu, baglanti))
            {
                if (parametreler != null)
                    komut.Parameters.AddRange(parametreler);

                var tablo = new DataTable();
                using (var adaptor = new SqlDataAdapter(komut))
                {
                    adaptor.Fill(tablo);
                }
                return tablo;
            }
        }

        public int ExecuteNonQuery(string sorgu, params SqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAl())
            using (var komut = new SqlCommand(sorgu, baglanti))
            {
                if (parametreler != null)
                    komut.Parameters.AddRange(parametreler);

                return komut.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string sorgu, params SqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAl())
            using (var komut = new SqlCommand(sorgu, baglanti))
            {
                if (parametreler != null)
                    komut.Parameters.AddRange(parametreler);

                return komut.ExecuteScalar();
            }
        }
    }
}