using System;

class Program
{
    static void Main(string[] args)
    {
        UserService userService = new UserService();
        RequestService requestService = new RequestService();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BARANGAY SYSTEM ===");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Full Name: ");
                string name = Console.ReadLine();

                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                userService.Register(name, username, password);

                Console.WriteLine("User Registered!");
                Console.ReadLine();
            }
            else if (choice == "2")
            {
                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                User user = userService.Login(username, password);

                if (user != null)
                {
                    Console.WriteLine("Login Successful!");
                    Console.ReadLine();

                    if (user.Role == "Admin")
                        AdminMenu(requestService);
                    else
                        ResidentMenu(user, requestService);
                }
                else
                {
                    Console.WriteLine("Invalid Login!");
                    Console.ReadLine();
                }
            }
            else if (choice == "3")
            {
                break;
            }
        }
    }

    // ===================== ADMIN MENU (UPDATED) =====================
    static void AdminMenu(RequestService requestService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ADMIN DASHBOARD ===");
            Console.WriteLine("1. Dashboard Summary");
            Console.WriteLine("2. View All Requests");
            Console.WriteLine("3. View Pending");
            Console.WriteLine("4. View Approved");
            Console.WriteLine("5. View Rejected");
            Console.WriteLine("6. Approve Request");
            Console.WriteLine("7. Reject Request");
            Console.WriteLine("8. Search Request");
            Console.WriteLine("9. Logout");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                requestService.GetDashboardSummary();
            }
            else if (choice == "2")
            {
                requestService.GetAllRequests();
                Console.ReadLine();
            }
            else if (choice == "3")
            {
                requestService.GetRequestsByStatus("Pending");
                Console.ReadLine();
            }
            else if (choice == "4")
            {
                requestService.GetRequestsByStatus("Approved");
                Console.ReadLine();
            }
            else if (choice == "5")
            {
                requestService.GetRequestsByStatus("Rejected");
                Console.ReadLine();
            }
            else if (choice == "6")
            {
                Console.Write("Enter Request ID to APPROVE: ");
                int id = int.Parse(Console.ReadLine());

                requestService.UpdateRequestStatus(id, "Approved");

                Console.WriteLine("Request Approved!");
                Console.ReadLine();
            }
            else if (choice == "7")
            {
                Console.Write("Enter Request ID to REJECT: ");
                int id = int.Parse(Console.ReadLine());

                requestService.UpdateRequestStatus(id, "Rejected");

                Console.WriteLine("Request Rejected!");
                Console.ReadLine();
            }
            else if (choice == "8")
            {
                Console.Write("Enter name or Request ID to search: ");
                string keyword = Console.ReadLine();

                requestService.SearchRequests(keyword);
            }
            else if (choice == "9")
            {
                break;
            }
        }
    }

    // ===================== RESIDENT MENU =====================
    static void ResidentMenu(User user, RequestService requestService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome " + user.FullName);
            Console.WriteLine("=== RESIDENT MENU ===");
            Console.WriteLine("1. Request Document");
            Console.WriteLine("2. Logout");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Select Document:");
                Console.WriteLine("1. Barangay Clearance");
                Console.WriteLine("2. Certificate of Residency");
                Console.WriteLine("3. Certificate of Indigency");

                string input = Console.ReadLine();

                int docId;

                if (int.TryParse(input, out docId))
                {
                    requestService.CreateRequest(user.UserId, docId);

                    Console.WriteLine("Request Submitted!");
                }
                else
                {
                    Console.WriteLine("Invalid input!");
                }

                Console.ReadLine();
            }
            else if (choice == "2")
            {
                break;
            }
        }
    }
}