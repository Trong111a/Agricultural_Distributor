using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agricultural_Distributor.Entity;
using System.Reflection.PortableExecutable;
using System.Windows.Controls;
using System.Windows;

namespace Agricultural_Distributor.DAO
{
    internal class EmployeeDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Employee employee;

        public EmployeeDAO() { }

        public EmployeeDAO(Employee employee)
        {
            this.employee = employee;
        }
        public List<Employee> LoadEmployee()
        {
            List<Employee> employees = new List<Employee>();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT employeeId, employeeName, birthday, sex, employeeAddress, phoneNumber, email, IsActive, position " +
                     "FROM Employee WHERE IsActive = 1 and autoId <> 1";
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            while (reader.Read())
            {
                string EmployeeId = reader.GetString(0);
                string EmployeeName = reader.GetString(1);
                DateTime Birthday = reader.GetDateTime(2);
                string Sex = reader.GetString(3);
                string EmployeeAddress = reader.GetString(4);
                string PhoneNumber = reader.GetString(5);
                string Email = reader.GetString(6);

                Employee employee = new Employee(EmployeeId, EmployeeName, Birthday, Sex, EmployeeAddress, PhoneNumber, Email);
                employees.Add(employee);
            }
            reader.Close();
            return employees;
        }
        public bool addEmployee(Employee employee, string position)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(employee.EmployeeName) ||
                    string.IsNullOrWhiteSpace(employee.EmployeeAddress) ||
                    string.IsNullOrWhiteSpace(employee.PhoneNumber) ||
                    string.IsNullOrWhiteSpace(employee.Email) ||
                    string.IsNullOrWhiteSpace(employee.Sex))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.");
                    return false;
                }

                connectSQL.Connect();

                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = "INSERT INTO Employee (employeeName, birthday, sex, employeeAddress, phoneNumber, email, isActive, position) " +
                     "VALUES (@employeeName, @birthday, @sex, @employeeAddress, @phoneNumber, @email, @isActive, @position)";

                sqlCmd.Connection = connectSQL.sqlCon;

                sqlCmd.Parameters.AddWithValue("@employeeName", employee.EmployeeName);
                sqlCmd.Parameters.AddWithValue("@birthday", employee.Birthday);
                sqlCmd.Parameters.AddWithValue("@sex", employee.Sex);
                sqlCmd.Parameters.AddWithValue("@employeeAddress", employee.EmployeeAddress);
                sqlCmd.Parameters.AddWithValue("@phoneNumber", employee.PhoneNumber);
                sqlCmd.Parameters.AddWithValue("@email", employee.Email);
                sqlCmd.Parameters.AddWithValue("@isActive", 1);

                // Xử lý giá trị position
                int positionValue = 0; // Mặc định là 0 (Nhân viên)
                if (position == "Quản lý")
                {
                    positionValue = 1;
                }

                sqlCmd.Parameters.AddWithValue("@position", positionValue);

                int rowsAffected = sqlCmd.ExecuteNonQuery();
                MessageBox.Show("Thêm nhân viên thành công");
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message);
                return false;
            }
        }


        public bool updateEmployee(Employee employee)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(employee.EmployeeName) ||
                    string.IsNullOrWhiteSpace(employee.EmployeeAddress) ||
                    string.IsNullOrWhiteSpace(employee.PhoneNumber) ||
                    string.IsNullOrWhiteSpace(employee.Email) ||
                    string.IsNullOrWhiteSpace(employee.Sex))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                connectSQL.Connect();

                string query = "UPDATE Employee SET " +
                               "employeeName = @EmployeeName, " +
                               "birthday = @Birthday, " +
                               "sex = @Sex, " +
                               "employeeAddress = @EmployeeAddress, " +
                               "phoneNumber = @PhoneNumber, " +
                               "email = @Email " +
                               "WHERE employeeId = @EmployeeId";

                SqlCommand cmd = new SqlCommand(query, connectSQL.sqlCon);
                cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                cmd.Parameters.AddWithValue("@Birthday", employee.Birthday);
                cmd.Parameters.AddWithValue("@Sex", employee.Sex);
                cmd.Parameters.AddWithValue("@EmployeeAddress", employee.EmployeeAddress);
                cmd.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", employee.Email);

                int rowsAffected = cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật thông tin nhân viên thành công");
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public bool deleteEmployee(string employeeId)
        {
            try
            {
                connectSQL.Connect();

                string query = "UPDATE Employee SET IsActive = 0 WHERE employeeId = @employeeId";

                using (SqlCommand sqlCmd = new SqlCommand(query, connectSQL.sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@employeeId", employeeId);

                    int rowsAffected = sqlCmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật trạng thái nhân viên: " + ex.Message);
                return false;
            }
        }
    }
}
