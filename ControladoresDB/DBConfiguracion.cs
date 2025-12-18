using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;

namespace PTZManagement.ControladoresDB
{
    internal class DBConfiguracion
    {
        DBConnection db;

        public DBConfiguracion()
        {
            db = new DBConnection();
        }

        public ConfiguracionModbus getConfiguracionModbus()
        {
            ConfiguracionModbus configuracionModbus = new ConfiguracionModbus();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `activado`, `direccionslave`, `numeroslave` FROM `configuracion`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        //configuracionModbus.activado = reader.GetInt32(0);
                        configuracionModbus.ipslave = reader.GetString(1);
                        configuracionModbus.numeroslave = reader.GetInt32(2);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get configuracion modbus  db " + ex);
            }
            return configuracionModbus;
        }

        internal Configuracion getConfiguracion()
        {
            Configuracion configuracion = new Configuracion();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `ipserverbdd`, `userserverbdd`, `passwordserverbdd`,`modo` FROM `configuracion`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        configuracion.ipserver = reader.GetString(0);
                        configuracion.userserver = reader.GetString(1);
                        configuracion.passwordserver = reader.GetString(2);
                        configuracion.modo = reader.GetInt32(3);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get configuracion server bdd  db " + ex);
            }
            return configuracion;
        }

        internal void udpdateModo(int modo)
        {
            try
            {
                string query = "UPDATE `configuracion` SET `modo`=@modo";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@modo", modo);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error update modo alimentacion " + ex.Message);
            }
        }
    }
}