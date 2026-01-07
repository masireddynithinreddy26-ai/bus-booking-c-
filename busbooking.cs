using System;
using System.Data.SqlClient;

namespace BusBookingApp
{
    class Program
    {
        static string conStr = @"Data Source=MASIREDDYNITHN\MSSQLSERVER01;Initial Catalog=BusBookingDB;Integrated Security=True";

        static void Register()
        {
            Console.Write("Enter Username: ");
            string uname = Console.ReadLine();
            Console.Write("Enter Password: ");
            string pass = Console.ReadLine();

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users VALUES(@u,@p)", con);
            cmd.Parameters.AddWithValue("@u", uname);
            cmd.Parameters.AddWithValue("@p", pass);

            cmd.ExecuteNonQuery();
            con.Close();

            Console.WriteLine("Registration Successful!");
        }

        static int Login()
        {
            Console.Write("Username: ");
            string u = Console.ReadLine();
            Console.Write("Password: ");
            string p = Console.ReadLine();

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
              "SELECT UserId FROM Users WHERE Username=@u AND Password=@p", con);

            cmd.Parameters.AddWithValue("@u", u);
            cmd.Parameters.AddWithValue("@p", p);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
                return Convert.ToInt32(dr["UserId"]);
            else
                return -1;
        }

        static void ViewBuses()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Buses", con);
            SqlDataReader dr = cmd.ExecuteReader();

            Console.WriteLine("\nBusId   Name             From        To        Seats");
            while (dr.Read())
            {
                Console.WriteLine($"{dr["BusId"],-7}{dr["BusName"],-15}{dr["FromCity"],-12}{dr["ToCity"],-10}{dr["Seats"]}");
            }
            con.Close();
        }

        static void BookTicket(int userId)
        {
            Console.Write("Enter Bus Id: ");
            int bid = int.Parse(Console.ReadLine());

            Console.Write("Seats: ");
            int seats = int.Parse(Console.ReadLine());

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
             "INSERT INTO Bookings VALUES(@u,@b,@s)", con);

            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@b", bid);
            cmd.Parameters.AddWithValue("@s", seats);
            cmd.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand(
             "UPDATE Buses SET Seats = Seats - @s WHERE BusId=@b", con);

            cmd2.Parameters.AddWithValue("@s", seats);
            cmd2.Parameters.AddWithValue("@b", bid);
            cmd2.ExecuteNonQuery();

            con.Close();
            Console.WriteLine("Ticket Booked Successfully!");
        }

        static void Main()
        {
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            int ch = int.Parse(Console.ReadLine());

            if (ch == 1)
                Register();

            int userId = Login();
            if (userId > 0)
            {
                ViewBuses();
                BookTicket(userId);
            }
            else
            {
                Console.WriteLine("Invalid Login!");
            }
        }
    }
}
