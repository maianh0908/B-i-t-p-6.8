using System.Data.SqlClient;

namespace DAL
{
    public class DBConnection
    {
        private static readonly string ConnectionString =
            @"Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}