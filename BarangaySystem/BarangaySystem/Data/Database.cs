using System.Data.SqlClient;

public class Database
{
    private static string connectionString =
       @"Server=.\SQLEXPRESS;Database=BarangayDB;Trusted_Connection=True;";
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}