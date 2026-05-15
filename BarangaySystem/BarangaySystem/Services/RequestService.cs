using System;
using System.Data.SqlClient;

public class RequestService
{
    // ===================== CREATE REQUEST =====================
    public void CreateRequest(int userId, int documentTypeId)
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"INSERT INTO Requests
                            (UserId, DocumentTypeId, Status)
                            VALUES(@userId, @docId, 'Pending')";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@docId", documentTypeId);

            cmd.ExecuteNonQuery();
        }
    }

    // ===================== GET ALL REQUESTS =====================
    public void GetAllRequests()
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"
            SELECT r.RequestId,
                   u.FullName,
                   d.Name AS DocumentName,
                   r.Status,
                   r.RequestDate
            FROM Requests r
            INNER JOIN Users u ON r.UserId = u.UserId
            INNER JOIN DocumentTypes d ON r.DocumentTypeId = d.DocumentTypeId
            ORDER BY r.RequestDate DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            PrintHeader("ALL REQUESTS");
            PrintData(reader);
        }
    }

    // ===================== FILTER BY STATUS =====================
    public void GetRequestsByStatus(string status)
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"
            SELECT r.RequestId,
                   u.FullName,
                   d.Name AS DocumentName,
                   r.Status,
                   r.RequestDate
            FROM Requests r
            INNER JOIN Users u ON r.UserId = u.UserId
            INNER JOIN DocumentTypes d ON r.DocumentTypeId = d.DocumentTypeId
            WHERE r.Status = @status
            ORDER BY r.RequestDate DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@status", status);

            SqlDataReader reader = cmd.ExecuteReader();

            PrintHeader(status.ToUpper() + " REQUESTS");
            PrintData(reader);
        }
    }

    // ===================== SEARCH REQUEST =====================
    public void SearchRequests(string keyword)
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"
            SELECT r.RequestId,
                   u.FullName,
                   d.Name AS DocumentName,
                   r.Status,
                   r.RequestDate
            FROM Requests r
            INNER JOIN Users u ON r.UserId = u.UserId
            INNER JOIN DocumentTypes d ON r.DocumentTypeId = d.DocumentTypeId
            WHERE u.FullName LIKE @keyword
               OR CAST(r.RequestId AS NVARCHAR) LIKE @keyword
            ORDER BY r.RequestDate DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

            SqlDataReader reader = cmd.ExecuteReader();

            PrintHeader("SEARCH RESULTS");
            PrintData(reader);
        }
    }

    // ===================== UPDATE STATUS =====================
    public void UpdateRequestStatus(int requestId, string status)
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"UPDATE Requests
                             SET Status = @status
                             WHERE RequestId = @id";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", requestId);

            cmd.ExecuteNonQuery();
        }
    }

    // ===================== DASHBOARD SUMMARY =====================
    public void GetDashboardSummary()
    {
        using (SqlConnection conn = Database.GetConnection())
        {
            conn.Open();

            string query = @"
            SELECT 
                COUNT(*) AS TotalRequests,
                SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS Pending,
                SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END) AS Approved,
                SUM(CASE WHEN Status = 'Rejected' THEN 1 ELSE 0 END) AS Rejected
            FROM Requests";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Console.Clear();

                Console.WriteLine("============================================================");
                Console.WriteLine("        BARANGAY DOCUMENT REQUEST SYSTEM");
                Console.WriteLine("============================================================");
                Console.WriteLine();
                Console.WriteLine("📊 DASHBOARD SUMMARY");
                Console.WriteLine();

                Console.WriteLine("Total Requests : " + reader["TotalRequests"]);
                Console.WriteLine("Pending        : " + reader["Pending"]);
                Console.WriteLine("Approved       : " + reader["Approved"]);
                Console.WriteLine("Rejected       : " + reader["Rejected"]);
            }

            Console.WriteLine("\n------------------------------------------------------------");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    // ===================== HEADER (UI STYLE) =====================
    private void PrintHeader(string title)
    {
        Console.Clear();

        Console.WriteLine("============================================================");
        Console.WriteLine("        BARANGAY DOCUMENT REQUEST SYSTEM");
        Console.WriteLine("============================================================");
        Console.WriteLine();
        Console.WriteLine("📌 " + title.ToUpper());
        Console.WriteLine();

        Console.WriteLine(
            "ID".PadRight(6) +
            "NAME".PadRight(22) +
            "DOCUMENT".PadRight(25) +
            "STATUS".PadRight(15) +
            "DATE"
        );

        Console.WriteLine("------------------------------------------------------------");
    }

    // ===================== DATA DISPLAY (WITH COLORS) =====================
    private void PrintData(SqlDataReader reader)
    {
        bool hasData = false;

        while (reader.Read())
        {
            hasData = true;

            string status = reader["Status"].ToString();
            ConsoleColor original = Console.ForegroundColor;

            if (status == "Pending")
                Console.ForegroundColor = ConsoleColor.Yellow;
            else if (status == "Approved")
                Console.ForegroundColor = ConsoleColor.Green;
            else if (status == "Rejected")
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                reader["RequestId"].ToString().PadRight(6) +
                reader["FullName"].ToString().PadRight(22) +
                reader["DocumentName"].ToString().PadRight(25) +
                status.PadRight(15) +
                Convert.ToDateTime(reader["RequestDate"]).ToString("yyyy-MM-dd")
            );

            Console.ForegroundColor = original;
        }

        if (!hasData)
        {
            Console.WriteLine("No requests found.");
        }

        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}