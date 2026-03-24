using Agricultural_Distributor.Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Agricultural_Distributor.DAO
{
    internal class RevenueDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Revenue revenue;

        public RevenueDAO() { }

        public RevenueDAO(Revenue revenue)
        {
            this.revenue = revenue;
        }

        public List<Revenue> LoadProduct()
        {
            List<Revenue> productList = new List<Revenue>();

            try
            {
                connectSQL.Connect();

                string query = @"
            SELECT DISTINCT productId, productName, purchasePrice, sellingPrice
            FROM Product;";

                using (SqlCommand cmd = new SqlCommand(query, connectSQL.sqlCon))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Revenue revenue = new Revenue
                        {
                            ProductId = reader.GetString(0),
                            ProductName = reader.GetString(1),
                            PurchasePrice = (float)reader.GetDouble(2),
                            SellPrice = (float)reader.GetDouble(3),
                            Quantity = 0, // Mặc định nếu không có
                            TransactionDate = DateTime.MinValue // Mặc định nếu không có
                        };

                        productList.Add(revenue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải sản phẩm: " + ex.Message);
            }

            return productList;
        }


        public List<List<float>> GetRevenueByYear(List<string> listProducts, string year)
        {
            List<List<float>> revenueByYear = new List<List<float>>();
            try
            {
                connectSQL.Connect();

                string query = @"
                SELECT 
                    p.productName,
                    MONTH(t.DateOfImplementation) AS [Month],
                    SUM((p.sellingPrice - p.purchasePrice) * rd.quantity) AS Revenue

                FROM Transactions t
                JOIN Receipt r ON t.receiptId = r.receiptId
                JOIN ReceiptDetail rd ON r.receiptId = rd.receiptId
                JOIN Product p ON rd.productId = p.productId
                WHERE YEAR(t.DateOfImplementation) = @year
                    AND p.productName IN (" + string.Join(",", listProducts.Select((_, i) => $"@p{i}")) + @")
                GROUP BY p.productName, MONTH(t.DateOfImplementation)
                ORDER BY MONTH(t.DateOfImplementation);";
                using (SqlCommand cmd = new SqlCommand(query, connectSQL.sqlCon))
                {
                    cmd.Parameters.AddWithValue("@year", int.Parse(year));
                    for (int i = 0; i < listProducts.Count; i++)
                    {
                        cmd.Parameters.AddWithValue($"@p{i}", listProducts[i]);
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        revenueByYear.Add(new List<float>(new float[listProducts.Count]));
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string productName = reader.GetString(0);
                            int month = reader.GetInt32(1);
                            float revenue = (float)reader.GetDouble(2);

                            int productIndex = listProducts.IndexOf(productName);
                            if (productIndex >= 0 && month >= 1 && month <= 12)
                            {
                                revenueByYear[month - 1][productIndex] = revenue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn doanh thu theo năm: " + ex.Message);
            }

            return revenueByYear;
        }

        public List<List<float>> GetRevenueAll(List<string> productNames, out string[] years)
        {
            List<List<float>> allRevenues = new List<List<float>>();
            HashSet<int> yearSet = new HashSet<int>();
            Dictionary<string, Dictionary<int, float>> revenueData = new Dictionary<string, Dictionary<int, float>>();

            try
            {
                connectSQL.Connect();

                string query = $@"
                SELECT 
                    p.productName,
                    YEAR(t.DateOfImplementation) AS year,
                    SUM((p.sellingPrice - p.purchasePrice) * rd.quantity) AS revenue
                FROM Transactions t
                    JOIN Receipt r ON t.receiptId = r.receiptId
                    JOIN ReceiptDetail rd ON r.receiptId = rd.receiptId
                    JOIN Product p ON rd.productId = p.productId
                WHERE p.productName IN ({string.Join(",", productNames.Select((_, i) => $"@p{i}"))})
                GROUP BY p.productName, YEAR(t.DateOfImplementation)
                ORDER BY p.productName, year;";

                using (SqlCommand cmd = new SqlCommand(query, connectSQL.sqlCon))
                {
                    for (int i = 0; i < productNames.Count; i++)
                    {
                        cmd.Parameters.AddWithValue($"@p{i}", productNames[i]);
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string productName = reader.GetString(0);
                            int year = reader.GetInt32(1);
                            float revenue = (float)reader.GetDouble(2);

                            yearSet.Add(year);

                            if (!revenueData.ContainsKey(productName))
                                revenueData[productName] = new Dictionary<int, float>();

                            revenueData[productName][year] = revenue;
                        }
                    }
                }

                // Sắp xếp các năm
                var sortedYears = yearSet.OrderBy(y => y).ToList();
                years = sortedYears.Select(y => y.ToString()).ToArray();

                // Tạo bảng doanh thu theo từng sản phẩm, từng năm
                foreach (var product in productNames)
                {
                    List<float> revenues = new List<float>();
                    foreach (var y in sortedYears)
                    {
                        if (revenueData.ContainsKey(product) && revenueData[product].ContainsKey(y))
                            revenues.Add(revenueData[product][y]);
                        else
                            revenues.Add(0f); // Không có dữ liệu doanh thu cho năm này
                    }
                    allRevenues.Add(revenues);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê doanh thu theo năm: " + ex.Message);
                years = Array.Empty<string>();
            }

            return allRevenues;
        }
    }
}
