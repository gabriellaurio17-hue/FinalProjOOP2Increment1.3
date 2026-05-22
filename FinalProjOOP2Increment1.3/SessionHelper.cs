using System;
using System.Data.OleDb;
using System.Net;

namespace FinalProjOOP2Increment1._3
{
    public static class SessionHelper
    {
        public static int? CurrentSessionId { get; set; }

        public static int LogLogin(int userId, string ipAddress = "")
        {
            try
            {
                string query = "INSERT INTO UserSessions (UserID, LoginTime, IPAddress) VALUES (?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@LoginTime", DateTime.Now) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@IPAddress", ipAddress) { OleDbType = OleDbType.VarChar });

                // Get the newly created SessionID
                string getSessionIdQuery = "SELECT MAX(SessionID) FROM UserSessions WHERE UserID = ?";
                var result = DatabaseHelper.ExecuteScalar(getSessionIdQuery,
                    new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer });

                if (result != null && result != DBNull.Value)
                {
                    CurrentSessionId = Convert.ToInt32(result);
                    return CurrentSessionId.Value;
                }
            }
            catch (Exception ex)
            {
                // Log error but don't interrupt login process
                System.Diagnostics.Debug.WriteLine($"Error logging session: {ex.Message}");
            }
            return 0;
        }

        public static void LogLogout()
        {
            try
            {
                if (CurrentSessionId.HasValue)
                {
                    string query = "UPDATE UserSessions SET LogoutTime = ? WHERE SessionID = ?";
                    DatabaseHelper.ExecuteNonQuery(query,
                        new OleDbParameter("@LogoutTime", DateTime.Now) { OleDbType = OleDbType.Date },
                        new OleDbParameter("@SessionID", CurrentSessionId.Value) { OleDbType = OleDbType.Integer });

                    CurrentSessionId = null;
                }
            }
            catch (Exception ex)
            {
                // Log error but don't interrupt logout process
                System.Diagnostics.Debug.WriteLine($"Error logging logout: {ex.Message}");
            }
        }

        public static string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch { }
            return "Unknown";
        }
    }
}
