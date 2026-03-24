using Agricultural_Distributor.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Agricultural_Distributor.DAO
{
    internal class AccountDAO
    {
        private ConnectSQL connectSQL = new ConnectSQL();
        private Account account;

        public AccountDAO(Account account)
        {
            this.account = account;
        }

        public AccountDAO() { }

        public bool CheckLogin(string username, string password)
        {
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT * FROM Account WHERE Username = @username AND Pass = @password AND IsActive = 1";
            sqlCmd.Parameters.AddWithValue("@username", username);
            sqlCmd.Parameters.AddWithValue("@password", password);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();

            bool isValid = reader.HasRows;
            if (isValid && reader.Read())
            {
                account = new Account
                {
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    Pass = reader.GetString(reader.GetOrdinal("Pass")),
                    Email = reader["Email"] as string,
                    IsActive = reader["IsActive"] as bool?,
                    IsAdmin = reader["IsAdmin"] as bool?,
                    Id = reader["Id"] as string
                };
            }

            reader.Close();
            return isValid;
        }

        public Account GetLoggedInAccount()
        {
            return account;
        }

        public bool ResetPassword(string email, string newPassword)
        {
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "UPDATE Account SET pass = @newPassword WHERE email = @email AND IsActive = 1";
            sqlCmd.Parameters.AddWithValue("@newPassword", newPassword);
            sqlCmd.Parameters.AddWithValue("@email", email);
            sqlCmd.Connection = connectSQL.sqlCon;

            int rowsAffected = sqlCmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }


        public bool IsExistsEmail (string email)
        {
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT COUNT(*) FROM Account WHERE email = @email AND IsActive = 1";
            sqlCmd.Parameters.AddWithValue("@email", email);
            sqlCmd.Connection = connectSQL.sqlCon;

            int count = (int)sqlCmd.ExecuteScalar();
            return count > 0;
        }

        public List<string> GetAdminEmails()
        {
            List<string> emails = new List<string>();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT email FROM Account WHERE IsAdmin = 1 AND IsActive = 1";
            sqlCmd.Connection = connectSQL.sqlCon;

            using (SqlDataReader reader = sqlCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string email = reader["email"] as string;
                    if (!string.IsNullOrEmpty(email))
                    {
                        emails.Add(email);
                    }
                }
            }
            return emails;
        }

    }
}
