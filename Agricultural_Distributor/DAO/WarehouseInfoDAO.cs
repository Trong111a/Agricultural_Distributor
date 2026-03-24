using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agricultural_Distributor.Entity;

namespace Agricultural_Distributor.DAO
{
    using System.Data.SqlClient;
    internal class WarehouseInfoDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();

        public WarehouseInfoDAO() { }

        public WarehouseInfo GetInfoProduct(string productId)
        {
            WarehouseInfo warehouseInfo = new WarehouseInfo();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select quantity, measurementUnit from WarehouseInfo where productId = @proId";
            sqlCmd.Parameters.AddWithValue("@proId", productId);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            if (reader.Read())
            {
                int quan = reader.GetInt32(0);
                string mea = reader.GetString(1);
                
                warehouseInfo.ProductId = productId;
                warehouseInfo.Quantity = quan;
                warehouseInfo.MeasurementUnit = mea;
            }
            reader.Close();
            return warehouseInfo;
        }
        
        public DataTable GetInventoryReport()
        {
            connectSQL.Connect();
            SqlCommand cmd = new SqlCommand("proc_InventoryReport", connectSQL.sqlCon);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}
