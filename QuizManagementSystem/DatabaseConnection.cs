using System.Data.SqlClient;
using System.Configuration;

namespace QuizManagementSystem
{
    public class DatabaseConnection
    {
        private static string connectionString =
            ConfigurationManager.ConnectionStrings["QuizManagementDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}