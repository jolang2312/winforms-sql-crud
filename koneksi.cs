using Microsoft.Data.SqlClient;

namespace crud
{
    public class Koneksi
    {
        private static string connectionString =
            @"Server=localhost;Database=perpustakaan2;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}