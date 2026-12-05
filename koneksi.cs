using Microsoft.Data.SqlClient;

namespace kasirSederhana
{
    public class Koneksi
    {
        private static string connectionString =
            @"Server=localhost;Database=buku;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}   