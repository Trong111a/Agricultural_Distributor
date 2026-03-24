using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows;
using Agricultural_Distributor.Entity;
using System.Windows.Markup;

namespace Agricultural_Distributor.DAO
{
    internal class TransactionsDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Transactions transactions;

        public TransactionsDAO() { }

        public TransactionsDAO(Transactions transactions)
        {
            this.transactions = transactions;
        }

        public bool CreateTrans()
        {
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "insert into Transactions(employeeId, receiptId, customerId, deliveryAddress, DateOfImplementation, repayment) " +
                "values (@employeeId, @receiptId, @customerId, @deliveryAddress, GETDATE(), @repayment)";

            sqlCmd.Parameters.AddWithValue("@employeeId", transactions.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@receiptId", transactions.ReceiptId);
            sqlCmd.Parameters.AddWithValue("@customerId", transactions.CustomerId);
            sqlCmd.Parameters.AddWithValue("@deliveryAddress", transactions.DeliveryAddress);
            sqlCmd.Parameters.AddWithValue("@repayment", transactions.Repayment);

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

        public List<Transactions> LoadTrans(string typeOfReceipt, DateTime? dt)
        {
            if (dt == null)
            {
                List<Transactions> transactions = new List<Transactions>();
                connectSQL.Connect();
                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = "select t.transactionId, t.employeeId, t.receiptId, t.customerId from Transactions t " +
                    "join Receipt r on r.receiptId = t.receiptId where r.typeOfReceipt = @typeOfReceipt order by DateOfImplementation DESC";

                sqlCmd.Parameters.AddWithValue("@typeOfReceipt", typeOfReceipt);
                sqlCmd.Connection = connectSQL.sqlCon;

                SqlDataReader reader = sqlCmd.ExecuteReader();
                while (reader.Read())
                {
                    string transId = reader.GetString(0);
                    string empId = reader.GetString(1);
                    string receiptId = reader.GetString(2);
                    string cusId = reader.GetString(3);

                    Transactions trans = new Transactions(transId, empId, receiptId, cusId);

                    transactions.Add(trans);
                }
                reader.Close();
                return transactions;
            }
            else
            {
                List<Transactions> transactions = new List<Transactions>();
                connectSQL.Connect();
                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = "select t.transactionId, t.employeeId, t.receiptId, t.customerId from Transactions t " +
                    "join Receipt r on r.receiptId = t.receiptId where t.DateOfImplementation = @date and r.typeOfReceipt = @typeOfReceipt order by DateOfImplementation DESC";

                sqlCmd.Parameters.AddWithValue("@typeOfReceipt", typeOfReceipt);
                sqlCmd.Parameters.AddWithValue("@date", dt);
                sqlCmd.Connection = connectSQL.sqlCon;

                SqlDataReader reader = sqlCmd.ExecuteReader();
                while (reader.Read())
                {
                    string transId = reader.GetString(0);
                    string empId = reader.GetString(1);
                    string receiptId = reader.GetString(2);
                    string cusId = reader.GetString(3);

                    Transactions trans = new Transactions(transId, empId, receiptId, cusId);

                    transactions.Add(trans);
                }
                reader.Close();
                return transactions;
            }
            
        }

        public int GetRepayment(string transId)
        {
            int repay = 0;
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select repayment from Transactions where transactionId = @transId";

            sqlCmd.Parameters.AddWithValue("@transId", transId);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            if (reader.Read()) repay = reader.GetInt32(0);
            reader.Close();
            return repay;
        }

        public bool ConfirmTrans(string transId, double repay)
        {
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "update Transactions set repayment = @repay where transactionId = @transId";

            sqlCmd.Parameters.AddWithValue("@repay", repay);
            sqlCmd.Parameters.AddWithValue("@transId", transId);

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
    }
}
