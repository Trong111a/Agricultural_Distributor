using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Agricultural_Distributor
{
    internal class ConnectSQL
    {
        private string strCon = @"Data Source=LAPTOPCUAATOAN\SQLEXPRESS;Initial Catalog=AgriculturalAgent;Integrated Security=True;";
        public SqlConnection? sqlCon = null;

        public void Connect()
        {
            if (sqlCon == null)
            {
                sqlCon = new SqlConnection(strCon);
            }

            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open();
            }
        }
        public void Close()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
            {
                sqlCon.Close();
            }
        }

        public void Disconnect()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
            {
                sqlCon.Close();
            }
        }

    }
}
