using Agricultural_Distributor.Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Agricultural_Distributor.DAO
{
    internal class ScheduleDAO
    {
        ConnectSQL connectSQL = new ConnectSQL();
        Schedule schedule;

        public ScheduleDAO() { }

        public ScheduleDAO(Employee employee)
        {
            this.schedule = schedule;
        }
        public List<Schedule> LoadSchedule(DateTime date)
        {
            List<Schedule> schedules = new List<Schedule>();
            connectSQL.Connect();

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT Scheduleid, employeeid, employeename, datework, timecheckin, timecheckout, linkpicture " +
                                 "FROM schedule WHERE CAST(datework AS DATE) = @date";
            sqlCmd.Parameters.AddWithValue("@date", date.Date);
            sqlCmd.Connection = connectSQL.sqlCon;

            SqlDataReader reader = sqlCmd.ExecuteReader();
            while (reader.Read())
            {
                int ScheduleId = reader.GetInt32(0);
                string EmployeeId = reader.GetString(1);
                string EmployeeName = reader.GetString(2);
                DateTime DateWork = reader.GetDateTime(3);
                TimeSpan TimeCheckIn = reader.GetTimeSpan(4);
                TimeSpan TimeCheckOut = reader.GetTimeSpan(5);
                string LinkPicture = reader.GetString(6);

                Schedule schedule = new Schedule(ScheduleId, EmployeeId, EmployeeName, DateWork, TimeCheckIn, TimeCheckOut, LinkPicture);
                schedules.Add(schedule);
            }
            reader.Close();
            return schedules;
        }

        public void InsertSchedule(Schedule schedule)
        {
            try
            {
                connectSQL.Connect();

                DateTime today = DateTime.Today;

                // Kiểm tra xem employeeId đã có lịch làm việc trong ngày hôm nay chưa
                using (SqlCommand checkCmd = new SqlCommand(@"
            SELECT COUNT(*) FROM Schedule 
            WHERE employeeid = @employeeid AND datework = @datework", connectSQL.sqlCon))
                {
                    checkCmd.Parameters.AddWithValue("@employeeid", schedule.EmployeeId);
                    checkCmd.Parameters.AddWithValue("@datework", today);
                    

                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Nhân viên đã được thêm vào lịch làm việc hôm nay.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                }
                using (SqlCommand cmd = new SqlCommand(@"
            INSERT INTO schedule (employeeid, employeename, datework, timecheckin, timecheckout, linkpicture)
            VALUES (@employeeid, @employeename, @datework, @timecheckin, @timecheckout, @linkpicture)", connectSQL.sqlCon))
                {
                    cmd.Parameters.AddWithValue("@employeeid", schedule.EmployeeId);
                    cmd.Parameters.AddWithValue("@employeename", schedule.EmployeeName);
                    cmd.Parameters.AddWithValue("@datework", today);
                    cmd.Parameters.AddWithValue("@timecheckin", schedule.TimeCheckIn);
                    cmd.Parameters.AddWithValue("@timecheckout", schedule.TimeCheckOut);
                    cmd.Parameters.AddWithValue("@linkpicture", "");

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm lịch làm việc: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        public void updateSchedule(string employeeId, DateTime dateWork, TimeSpan timeCheckIn, TimeSpan timeCheckOut)
        {
            connectSQL.Connect();

            string query = @"UPDATE Schedule 
                     SET timecheckin = @timecheckin, timecheckout = @timecheckout 
                     WHERE employeeid = @employeeid AND datework = @datework";

            using (SqlCommand cmd = new SqlCommand(query, connectSQL.sqlCon))
            {
                cmd.Parameters.AddWithValue("@timecheckin", timeCheckIn);
                cmd.Parameters.AddWithValue("@timecheckout", timeCheckOut);
                cmd.Parameters.AddWithValue("@employeeid", employeeId);
                cmd.Parameters.AddWithValue("@datework", dateWork);

                cmd.ExecuteNonQuery();
            }
        }
        public void insertPicture(string employeeId, DateTime dateWork, string imagePath)
        {
            connectSQL.Connect();

            string query = @"UPDATE Schedule 
                     SET linkpicture = @linkpicture 
                     WHERE employeeid = @employeeid AND datework = @datework";

            using (SqlCommand cmd = new SqlCommand(query, connectSQL.sqlCon))
            {
                cmd.Parameters.AddWithValue("@linkpicture", imagePath);
                cmd.Parameters.AddWithValue("@employeeid", employeeId);
                cmd.Parameters.AddWithValue("@datework", dateWork);

                cmd.ExecuteNonQuery();
            }
        }
  
    }
}
