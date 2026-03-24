using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agricultural_Distributor.Entity;
using System.Data.SqlTypes;
using System.Windows;

namespace Agricultural_Distributor.DAO
{
    internal class ReceiptDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Receipt receipt;

        public ReceiptDAO() { }

        public ReceiptDAO(Receipt receipt)
        {
            this.receipt = receipt;
        }

        public string? CreateReceipt(Receipt receipt)
        {

            string receiptId = "";

            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand("proc_CreateOrder", connectSQL.sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@priceTotal", receipt.PriceTotal);
            sqlCmd.Parameters.AddWithValue("@typeOfReceipt", receipt.TypeOfReceipt);
            sqlCmd.Parameters.AddWithValue("@discount", receipt.Discount);
            sqlCmd.Parameters.AddWithValue("@note", receipt.Note);

            SqlParameter outputReceiptId = new SqlParameter("@receiptId", SqlDbType.VarChar, 5)
            {
                Direction = ParameterDirection.Output
            };
            sqlCmd.Parameters.Add(outputReceiptId);

            sqlCmd.Connection = connectSQL.sqlCon;

            try
            {
                sqlCmd.ExecuteNonQuery();
                receiptId = outputReceiptId.Value.ToString();
                return receiptId;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public bool AddReceiptDetail(ReceiptDetail receiptDetail)
        {
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "insert into ReceiptDetail values(@receiptId, @productId, @productName, @quantity, @unitPrice)";

            sqlCmd.Parameters.AddWithValue("@receiptId", receiptDetail.ReceiptId);
            sqlCmd.Parameters.AddWithValue("@productId", receiptDetail.ProductId);
            sqlCmd.Parameters.AddWithValue("@productName", receiptDetail.ProductName);
            sqlCmd.Parameters.AddWithValue("@quantity", receiptDetail.Quantity);
            sqlCmd.Parameters.AddWithValue("@unitPrice", receiptDetail.UnitPrice);

            sqlCmd.Connection = connectSQL.sqlCon;

            try
            {
                int result = sqlCmd.ExecuteNonQuery();
                if (result > 0) return true;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return false;
            }
            return false;
        }

        public List<ReceiptDetail> GetReceiptDetailList(string receiptId)
        {
            List<ReceiptDetail> receiptDetails = new List<ReceiptDetail>();
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select * from ReceiptDetail where receiptId = @receiptId";

            sqlCmd.Parameters.AddWithValue("@receiptId", receiptId);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            while (reader.Read())
            {
                string proId = reader.GetString(1);
                string proName = reader.GetString(2);
                int quantity = reader.GetInt32(3);
                double unitPrice = reader.GetDouble(4);

                ReceiptDetail receiptDetail = new ReceiptDetail(proId, proName, quantity, unitPrice);
                receiptDetails.Add(receiptDetail);
            }
            reader.Close();
            return receiptDetails;
        }

        public Receipt GetReceipt(string receiptId)
        {
            Receipt receipt = new Receipt();
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select * from Receipt where receiptId = @receiptId";

            sqlCmd.Parameters.AddWithValue("@receiptId", receiptId);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            if (reader.Read())
            {
                string recId = reader.GetString(1);
                double priceTotal = reader.GetDouble(3);
                double dis = reader.GetDouble(4);
                string note = reader.GetString(5);

                receipt.ReceiptId = recId;
                receipt.PriceTotal = priceTotal; 
                receipt.Note = note;
                receipt.Discount = dis;
                
            }
            reader.Close();
            return receipt;
        }

        public DataTable GetDailyRevenueReport(DateTime date)
        {
            connectSQL.Connect();
            SqlCommand cmd = new SqlCommand("proc_DailyRevenueReport", connectSQL.sqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReportDate", date);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public DataTable GetDailyExpenseReport(DateTime date)
        {
            connectSQL.Connect();
            SqlCommand cmd = new SqlCommand("proc_DailyExpenseReport", connectSQL.sqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReportDate", date);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public DataTable GetDailyDebtReportReport(DateTime date)
        {
            connectSQL.Connect();
            SqlCommand cmd = new SqlCommand("proc_DailyDebtReport", connectSQL.sqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReportDate", date);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}
