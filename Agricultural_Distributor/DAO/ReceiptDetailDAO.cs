using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agricultural_Distributor.Entity;
using System.Net.Http.Headers;
using System.Windows;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Agricultural_Distributor.DAO
{

    internal class ReceiptDetailDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();

        public ReceiptDetailDAO() { }

        public bool CheckProductExist (string productId)
        {
            connectSQL.Connect();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select * from ReceiptDetail where productId = @productId";

            sqlCmd.Parameters.AddWithValue("@productId", productId);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            if (reader.Read())
            {
                reader.Close();
                return true;
                

            }
            return false;
        }

        public void UpdateQuanReceiptDetail(ReceiptDetail receiptDetail, int quan)
        {
            try
            {
                connectSQL.Connect();
                using (SqlCommand sqlCmd = new SqlCommand("proc_UpdateQuanReceiptDetail", connectSQL.sqlCon))
                {
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@recpId", receiptDetail.ReceiptId);
                    sqlCmd.Parameters.AddWithValue("@prodId", receiptDetail.ProductId);
                    sqlCmd.Parameters.AddWithValue("@quantity", quan);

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
