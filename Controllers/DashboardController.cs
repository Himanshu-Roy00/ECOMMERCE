using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace E_commerce.Controllers
{
    public class DashboardController : Controller
    {
        private readonly string _connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ECOMMERCE;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";

        public IActionResult Dashboard()
        {
            ViewBag.Modulename = "Dashboard";

            var categoryNames = new List<string>();
            var categorySales = new List<decimal>();
            var categoryOrders = new List<int>();
            var monthNames = new List<string>();
            var monthSales = new List<decimal>();
            decimal totalSales = 0;
            int totalOrders = 0;

            string[] months = { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            // ✅ Category Sales
            using (var conn1 = new SqlConnection(_connStr))
            {
                conn1.Open();
                var cmd1 = new SqlCommand("Sp_Dashboard", conn1);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@Action", "CategorySales");
                var dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    categoryNames.Add(dr1["CategoryName"].ToString());
                    categorySales.Add(Convert.ToDecimal(dr1["TotalSales"]));
                    categoryOrders.Add(Convert.ToInt32(dr1["TotalOrders"]));
                }
                dr1.Close();
            }

            // ✅ Monthly Sales
            using (var conn2 = new SqlConnection(_connStr))
            {
                conn2.Open();
                var cmd2 = new SqlCommand("Sp_Dashboard", conn2);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@Action", "MonthlySales");
                var dr2 = cmd2.ExecuteReader();
                while (dr2.Read())
                {
                    int m = Convert.ToInt32(dr2["Month"]);
                    monthNames.Add(months[m]);
                    monthSales.Add(Convert.ToDecimal(dr2["TotalSales"]));
                }
                dr2.Close();
            }

            // ✅ Total Sales
            using (var conn3 = new SqlConnection(_connStr))
            {
                conn3.Open();
                var cmd3 = new SqlCommand("Sp_Dashboard", conn3);
                cmd3.CommandType = CommandType.StoredProcedure;
                cmd3.Parameters.AddWithValue("@Action", "TotalSales");
                var dr3 = cmd3.ExecuteReader();
                if (dr3.Read())
                {
                    totalSales = Convert.ToDecimal(dr3["TotalSales"]);
                    totalOrders = Convert.ToInt32(dr3["TotalOrders"]);
                }
                dr3.Close();
            }

            ViewBag.CategoryNames = categoryNames;
            ViewBag.CategorySales = categorySales;
            ViewBag.CategoryOrders = categoryOrders;
            ViewBag.MonthNames = monthNames;
            ViewBag.MonthSales = monthSales;
            ViewBag.TotalSales = totalSales;
            ViewBag.TotalOrders = totalOrders;

            return View();
        }
    }
}