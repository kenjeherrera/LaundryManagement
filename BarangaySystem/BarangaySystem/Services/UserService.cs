using System;
using System.Data.SqlClient;

public class UserService
{
    // ✅ REGISTER USER
    public void Register(string name, string username, string password)
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"INSERT INTO Users
            (FullName,Username,Password,Role)
            VALUES(@name,@username,@password,'Resident')";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            cmd.ExecuteNonQuery();
        }
    }

    // ✅ LOGIN USER (NEW METHOD)
    public User Login(string username, string password)
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"SELECT * FROM Users
                             WHERE Username=@username
                             AND Password=@password";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                User user = new User();

                user.UserId = (int)reader["UserId"];
                user.FullName = reader["FullName"].ToString();
                user.Username = reader["Username"].ToString();
                user.Role = reader["Role"].ToString();

                return user;
            }

            return null;
        }
    }
}