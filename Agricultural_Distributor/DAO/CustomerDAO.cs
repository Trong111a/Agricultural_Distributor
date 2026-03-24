using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agricultural_Distributor.Entity;
using System.Windows;
using System.Net;
using System.Xml.Linq;
using System.Data.SqlTypes;
using System.Security.Cryptography.Xml;
using System.Text.RegularExpressions;

namespace Agricultural_Distributor.DAO
{
    internal class CustomerDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Customer customer;

        public CustomerDAO() { }

        public CustomerDAO (Customer customer)
        {
            this.customer = customer;
        }

        public Customer? GetCustomer(string phone)
        {
            Customer customer = new Customer();
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select customerId, customerName, customerAddress, phoneNumber, email from Customer where phoneNumber=@phoneNumber";

            sqlCmd.Parameters.AddWithValue("@phoneNumber", phone);

            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            if (reader.Read())
            {
                string id = reader.GetString(0);
                string name = reader.GetString(1);
                string address = reader.GetString(2);
                string phoneCus = reader.GetString(3);
                string email = reader.GetString(4);

                customer.CustomerId = id;
                customer.CustomerName = name;
                customer.CustomerAddress = address;
                customer.PhoneNumber = phoneCus;
                customer.Email = email;
            }
            else customer = null;
            reader.Close();

            return customer;
            
        }

        public string? AddCustomer(Customer customer)
        {
            string customerId = "";
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand("proc_AddCustomer", connectSQL.sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;

            sqlCmd.Parameters.AddWithValue("@customerName", customer.CustomerName);
            sqlCmd.Parameters.AddWithValue("@customerAddress", customer.CustomerAddress);
            sqlCmd.Parameters.AddWithValue("@phoneNumber", customer.PhoneNumber);
            sqlCmd.Parameters.AddWithValue("@email", customer.Email);

            SqlParameter outputReceiptId = new SqlParameter("@customerId", SqlDbType.VarChar, 5)
            {
                Direction = ParameterDirection.Output
            };
            sqlCmd.Parameters.Add(outputReceiptId);

            sqlCmd.Connection = connectSQL.sqlCon;

            try
            {
                sqlCmd.ExecuteNonQuery();
                customerId = outputReceiptId.Value.ToString();
                return customerId;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            //try
            //{
            //    sqlCmd.ExecuteNonQuery();
            //    return true;
            //}
            //catch (SqlException ex)
            //{
            //    return false;
            //}
        }

        public bool UpdateCustomer(Customer customer)
        {
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "update Customer set customerName = @name, customerAddress = @address, email = @email where customerId = @id";

            sqlCmd.Parameters.AddWithValue("@name", customer.CustomerName);
            sqlCmd.Parameters.AddWithValue("@address", customer.CustomerAddress);
            sqlCmd.Parameters.AddWithValue("@email", customer.Email);
            sqlCmd.Parameters.AddWithValue("@id", customer.CustomerId);

            sqlCmd.Connection = connectSQL.sqlCon;

            try
            {
                int result = sqlCmd.ExecuteNonQuery();
                if (result > 0) return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            return false;
        }

        public List<Customer> LoadCustomer()
        {
            List<Customer> listCustomer = new List<Customer>();
            connectSQL.Connect();

            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.CommandText = "select customerId, customerName, customerAddress, phoneNumber, email from Customer";
            sqlCommand.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read()) 
            {
                string customerId = reader.GetString(0);
                string customerName = reader.GetString(1);
                string customerAddress = reader.GetString(2);
                string phoneNumber = reader.GetString(3);
                string email = reader.GetString(4);

                Customer customer = new Customer(customerId, customerName, customerAddress, phoneNumber, email);
                listCustomer.Add(customer);
            }
            reader.Close();
            return listCustomer;
        }

        public Customer GetCustomerByID(string customerId)
        {
            Customer customer = new Customer();
            connectSQL.Connect();

            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.CommandText = "select customerId, customerName, customerAddress, phoneNumber, email from Customer where customerId = @customerId";
            sqlCommand.Connection = connectSQL.sqlCon;
            sqlCommand.Parameters.AddWithValue("@customerId", customerId);

            SqlDataReader reader = sqlCommand.ExecuteReader();
            if (reader.Read()) {
                string id = reader.GetString(0);
                string name = reader.GetString(1);
                string address = reader.GetString(2);
                string phoneCus = reader.GetString(3);
                string email = reader.GetString(4);

                customer.CustomerId = id;
                customer.CustomerName = name;
                customer.CustomerAddress = address;
                customer.PhoneNumber = phoneCus;
                customer.Email = email;
            }
            reader.Close();
            return customer;
        }

        public string ValidInput(Customer customer)
        {
            if (!Regex.IsMatch(customer.PhoneNumber, @"^\d{10}$"))
            {
                return "Số điện thoại phải gồm đúng 10 chữ số!";
            }
            if (!Regex.IsMatch(customer.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Email không hợp lệ!";
            }
            if (CheckExistPhone(customer) != null) {
                return CheckExistPhone(customer);
            }
            if (CheckExistEmail(customer) != null){
                return CheckExistEmail(customer);
            }
            return null;

        }

        public string CheckExistPhone(Customer customer) {
            connectSQL.Connect();
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.CommandText = "select count (*) from Customer where phoneNumber = @phone and customerId != @id";
            sqlCommand.Connection = connectSQL.sqlCon;

            sqlCommand.Parameters.AddWithValue("@phone", customer.PhoneNumber);
            sqlCommand.Parameters.AddWithValue("@id", customer.CustomerId);

            int count = (int)sqlCommand.ExecuteScalar();
            if (count > 0)
            {
                return "Số điện thoại đã tồn tại cho 1 khách hàng khác";
            }
            return null;
        }

        public string CheckExistEmail(Customer customer)
        {
            connectSQL.Connect();
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.CommandText = "select count (*) from Customer where email = @email and customerId != @id";
            sqlCommand.Connection = connectSQL.sqlCon;

            sqlCommand.Parameters.AddWithValue("@email", customer.Email);
            sqlCommand.Parameters.AddWithValue("@id", customer.CustomerId);

            int count = (int)sqlCommand.ExecuteScalar();
            if (count > 0)
            {
                return "Email đã tồn tại cho 1 khách hàng khác";
            }
            return null;
        }

        public List<Customer> SearchCustomer(string keyword)
        {
            List<Customer> list = new List<Customer>();
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCommand = new SqlCommand("proc_SearchTable", connectSQL.sqlCon))
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    sqlCommand.Parameters.AddWithValue("@TableName", "Customer");
                    sqlCommand.Parameters.AddWithValue("@Keyword", keyword);

                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        Customer newCustomer = new Customer()
                        {
                            CustomerId = reader["customerId"].ToString(),
                            CustomerName = reader["customerName"].ToString(),
                            CustomerAddress = reader["customerAddress"].ToString(),
                            PhoneNumber = reader["phoneNumber"].ToString(),
                            Email = reader["email"].ToString(),
                        };
                        list.Add(newCustomer);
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
            return list;
        }

        public bool CheckExist(string email)
        {
            connectSQL.Connect();

            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.CommandText = "select 1 from Customer where email = @email";
            
            sqlCommand.Parameters.AddWithValue("@email", email);
            sqlCommand.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCommand.ExecuteReader();
            if (reader.Read())
            {
                reader.Close();
                return true;
            }
            return false;
        }
    }
}
