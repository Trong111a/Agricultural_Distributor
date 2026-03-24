using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agricultural_Distributor.Entity;
using System.Data;
using System.Windows;
using System.Xml.Linq;
using Microsoft.Win32;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Data.SqlTypes;
using Agricultural_Distributor.DTO;

namespace Agricultural_Distributor.DAO
{
    internal class ProductDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Product product;
        private byte[]? imageBytes = null;

        public ProductDAO (Product product)
        {
            this.product = product;
        }

        public ProductDAO() { }

        public double Total => product.IsSelected ? product.PurchasePrice * product.QuantitySelect : 0;

        public List<Product> LoadProduct()
        {
            List<Product> products = new List<Product>();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select p.ProductId, p.productName, p.qualityStandard, p.purchasePrice, p.sellingPrice, w.quantity, w.measurementUnit " +
                "from Product p join WarehouseInfo w on p.ProductId = w.productId where IsActive = 1 order by productName";
            sqlCmd.Connection = connectSQL.sqlCon;
                SqlDataReader reader = sqlCmd.ExecuteReader();
                while (reader.Read())
                {
                    string productId = reader.GetString(0);
                    string name = reader.GetString(1);
                    string quanlityStandard = reader.GetString(2);
                    double purchasePrice = reader.GetDouble(3);
                    double sellingPrice = reader.GetDouble(4);                
                    int quantity = reader.GetInt32(5);
                    string meaUnit = reader.GetString(6);

                    Product product = new Product(productId, name, quanlityStandard, purchasePrice, sellingPrice, quantity, meaUnit);
                    products.Add(product);
                }
                reader.Close();          
            return products;
        }

        public List<Product> GetProductList()
        {
            List<Product> products = new List<Product>();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select p.ProductId, p.productName, p.qualityStandard, p.purchasePrice, p.sellingPrice, p.photo, w.quantity, w.measurementUnit " +
               "from Product p join WarehouseInfo w on p.ProductId = w.productId where p.IsActive = 1";
            sqlCmd.Connection = connectSQL.sqlCon;
            try
            {
                SqlDataReader reader = sqlCmd.ExecuteReader();

                while (reader.Read())
                {
                    string productId = reader.GetString(0);
                    string name = reader.GetString(1);
                    string quanlityStandard = reader.GetString(2);
                    double purchasePrice = reader.GetDouble(3);
                    double sellingPrice = reader.GetDouble(4);
                    byte[] photo = null;
                    if (!reader.IsDBNull(5))
                    {
                        photo = reader.GetSqlBytes(5).Value;
                    }
                    int quantity = reader.GetInt32(6);
                    string meaUnit = reader.GetString(7);
                    Product product = new Product(productId, name, quanlityStandard, purchasePrice, sellingPrice, photo, quantity, meaUnit);
                    products.Add(product);
                }
                reader.Close();
            }
            
             catch (Exception ex)
            {
                MessageBox.Show("LỖI KHI TẢI SẢN PHẨM" + ex.Message);
            }
            finally
            {
                connectSQL.Close();
            }
            return products;

        }
        public string CheckInfo(Product product)
        {
            if (!Regex.IsMatch(product.MeasurementUnit, @"^[a-zA-Z]+$"))
            {
                return "Đơn vị chỉ được chứa các chữ cái (không chứa số hoặc ký tự đặc biệt)";
            }

            if (product.PurchasePrice <= 0 || product.SellingPrice <=0)
            {
                return "Vui lòng nhập giá lớn hơn 0";
            }

            if (product.Quantity < 0)
            {
                return "Vui lòng nhập số lượng lớn hơn 0";
            }
            return null;
        }

        public string? AddProduct(Product product)
        {
            string proId = "";

            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand("proc_AddProduct", connectSQL.sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@productName", product.Name);
            sqlCmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
            sqlCmd.Parameters.AddWithValue("@qualityStandard", product.QualityStandard);
            sqlCmd.Parameters.AddWithValue("@quantityInStock", product.Quantity);
            sqlCmd.Parameters.AddWithValue("@measurementUnit", product.MeasurementUnit);

            SqlParameter outputProId = new SqlParameter("@proId", SqlDbType.VarChar, 5)
            {
                Direction = ParameterDirection.Output
            };
            sqlCmd.Parameters.Add(outputProId);

            sqlCmd.Connection = connectSQL.sqlCon;
            try
            {
                sqlCmd.ExecuteNonQuery();
                proId = outputProId.Value.ToString();
                return proId;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public Product GetProductByID(string ProductId)
        {
            Product product = new Product() ;
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCmd = new SqlCommand("proc_GetProductById", connectSQL.sqlCon))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@productId", ProductId);
                    SqlDataReader reader = sqlCmd.ExecuteReader();
                    if (reader.Read())
                    {
                        product = new Product()
                        {
                            ProductId = ProductId,
                            Name = reader["productName"].ToString(),
                            PurchasePrice = Convert.ToDouble(reader["purchasePrice"]),
                            SellingPrice = Convert.ToDouble(reader["sellingPrice"]),
                            QualityStandard = reader["qualityStandard"].ToString(),
                            MeasurementUnit = reader["measurementUnit"].ToString(),
                            Quantity = Convert.ToInt32(reader["quantity"]),
                            Photo = reader["photo"] == DBNull.Value ? null : (byte[])reader["photo"],
                        };
                    }                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("LỖI: " + ex.Message);
            }
            finally
            {
                connectSQL.Close();
            }
            return product;
        }
        public byte[] InsertImage(Image photo)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "ImageFiles|*.jpg;*.jpeg;*.png;*.webp";

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;

                imageBytes = Utils.ConvertImageToBytes(filePath);

                photo.Source = Utils.ConvertBytesToImage(imageBytes);

            }
            return imageBytes;
        }

        public void UpdateProduct(Product product)
        {
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCmd = new SqlCommand("proc_UpdateProduct", connectSQL.sqlCon))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                    sqlCmd.Parameters.AddWithValue("@productName", product.Name);
                    sqlCmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
                    sqlCmd.Parameters.AddWithValue("@sellingPrice", product.SellingPrice);
                    sqlCmd.Parameters.AddWithValue("@qualityStandard", product.QualityStandard);
                    sqlCmd.Parameters.AddWithValue("@quantityInStock", product.Quantity);
                    sqlCmd.Parameters.AddWithValue("@measurementUnit", product.MeasurementUnit);
                    
                    if (product.Photo != null)
                    {
                        sqlCmd.Parameters.AddWithValue("@photo", product.Photo);
                    }
                    else
                    {
                        sqlCmd.Parameters.Add("@photo", SqlDbType.VarBinary).Value = DBNull.Value;
                    }
                    sqlCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connectSQL.Close();
            }
        }

        public void DeleteProduct(string productId)
        {
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCmd = new SqlCommand("delete from Product where ProductId = @productId", connectSQL.sqlCon))
                {
                    sqlCmd.CommandType = CommandType.Text;
                    sqlCmd.Parameters.AddWithValue("@productId", productId);
                    sqlCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("LỖI KHI XOÁ SẢN PHẨM: " + ex.Message);
            }
            finally
            {
                connectSQL.Close();
            }
        }

        public List<Product> SearchProduct(string sql, string keyword)
        {
            List<Product> products = new List<Product>();
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCommand = new SqlCommand(sql, connectSQL.sqlCon))
                {
                    sqlCommand.CommandType = CommandType.Text;


                    //sqlCommand.Parameters.AddWithValue("@Keyword", keyword + "%");
                    sqlCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        Product product = new Product()
                        {
                            ProductId = reader["ProductId"].ToString(),
                            Name = reader["productName"].ToString(),
                            PurchasePrice = Convert.ToDouble(reader["purchasePrice"]),
                            SellingPrice = Convert.ToDouble(reader["sellingPrice"]),
                            QualityStandard = reader["qualityStandard"].ToString(),
                            MeasurementUnit = reader["measurementUnit"].ToString(),
                            Quantity = Convert.ToInt32(reader["quantity"]),
                            Photo = reader["photo"] == DBNull.Value ? null : (byte[])reader["photo"],
                        };
                        products.Add(product);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connectSQL.Close();
            }
            return products;
        }

        public List<QuanMonth> GetQuanMonth(string productId)
        {
            List<QuanMonth> quanMonths = new List<QuanMonth>();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select FORMAT(t.DateOfImplementation, 'yyyy-MM') AS [Month], SUM(rd.quantity)" +
                " from Transactions t join Receipt r on r.receiptId = t.receiptId join ReceiptDetail rd on rd.receiptId = r.receiptId" +
                " where rd.productId = @proId and r.typeOfReceipt = 'Bán' group by FORMAT(t.DateOfImplementation, 'yyyy-MM') order by [Month]";

            sqlCmd.Parameters.AddWithValue("@proId", productId);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            while (reader.Read())
            {
                string dt = reader.GetString(0);
                int quan = reader.GetInt32(1);
                QuanMonth quanMonth = new QuanMonth();
                quanMonth.Month = dt;
                quanMonth.Quan = quan;
                quanMonths.Add(quanMonth);
            }
            reader.Close();
            return quanMonths;
        }

        public void UpdateQuanPurPriceProduct(Product product)
        {
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCmd = new SqlCommand("proc_UpdateQuanPurPriceProduct", connectSQL.sqlCon))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                    sqlCmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
                    sqlCmd.Parameters.AddWithValue("@quantityInStock", product.Quantity);

                    sqlCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connectSQL.Close();
            }
        }

    }


}
