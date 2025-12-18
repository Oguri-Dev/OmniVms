using MySql.Data.MySqlClient;
using System;

namespace PTZManagement.Conexiones
{
    public class DBConnection
    {
        public string Server = "localhost";
        public string DatabaseName = "camerasapp";
        public string UserName = "omnifish";
        public string Password = "Omnipass123";
        public bool error;

        public DBConnection()
        {
            string connstring = string.Format("Server={0}; database={1}; UID={2}; password={3}", Server, DatabaseName, UserName, Password);
            Connection = new MySqlConnection(connstring);
        }
        public DBConnection(String Server, String DatabaseName, String UserName, String Password)
        {
            this.Server = Server;
            this.DatabaseName = DatabaseName;
            this.UserName = UserName;
            this.Password = Password;
            string connstring = string.Format("Server={0}; database={1}; UID={2}; password={3}", Server, DatabaseName, UserName, Password);
            Connection = new MySqlConnection(connstring);
        }


        public MySqlConnection Connection { get; set; }

        public bool Connect()
        {
            try
            {
                Connection.Open();
                error = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                error = true;
                return false;
            }
            return true;
        }

        public void Close()
        {
            Connection.Close();
        }
    }
}