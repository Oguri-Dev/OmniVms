using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;

namespace PTZManagement.ControladoresDB
{
    internal class DBCentro
    {
        DBConnection db;

        public DBCentro()
        {
            db = new DBConnection();
        }

        public void updateCentro(Centro centro)
        {
            try
            {
                string query = "UPDATE centro SET `nombre`=@nombre, " +
                    "`tamaniojaula`=@tamaniojaula," +
                    "`camarasporjaula`=@camarasporjaula," +
                    "`fechaapertura`=@fechaapertura, " +
                    "`jefecentro`=@jefecentro, " +
                    "`ubicacion`=@ubicacion, " +
                    "`fono`=@fono," +
                    "`email`=@email, " +
                    "`modulo1`=@modulo1, " +
                    "`lineasmodulo1`=@lineasmodulo1, " +
                    "`jaulasmodulos1`=@jaulasmodulos1, " +
                    "`modulo2`=@modulo2, " +
                    "`lineasmodulo2`=@lineasmodulo2, " +
                    "`jaulasmodulos2`=@jaulasmodulos2, " +
                    "`serial`=@serial, " +
                    "`logo`=@logo";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", centro.nombre);
                    cmd.Parameters.AddWithValue("@tamaniojaula", centro.tamaniojaula);
                    cmd.Parameters.AddWithValue("@camarasporjaula", centro.camarasporjaula);
                    cmd.Parameters.AddWithValue("@fechaapertura", centro.fechaapertura);
                    cmd.Parameters.AddWithValue("@jefecentro", centro.jefecentro);
                    cmd.Parameters.AddWithValue("@ubicacion", centro.ubicacion);
                    cmd.Parameters.AddWithValue("@fono", centro.fono);
                    cmd.Parameters.AddWithValue("@email", centro.email);
                    cmd.Parameters.AddWithValue("@modulo1", centro.modulo1);
                    cmd.Parameters.AddWithValue("@lineasmodulo1", centro.lineasmodulo1);
                    cmd.Parameters.AddWithValue("@jaulasmodulos1", centro.jaulasmodulos1);
                    cmd.Parameters.AddWithValue("@modulo2", centro.modulo2);
                    cmd.Parameters.AddWithValue("@lineasmodulo2", centro.lineasmodulo2);
                    cmd.Parameters.AddWithValue("@jaulasmodulos2", centro.jaulasmodulos2);
                    cmd.Parameters.AddWithValue("@serial", centro.serial);
                    cmd.Parameters.AddWithValue("@logo", centro.logo);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine(ex.Message + " error update sub categoria d");
            }
        }

        public Centro getCentro()
        {
            Centro centro = null;
            try
            {
                string query = "SELECT `nombre`, `tamaniojaula`, `camarasporjaula`, `fechaapertura`, `jefecentro`, `ubicacion`, `fono`, `email`, `modulo1`, `lineasmodulo1`, `jaulasmodulos1`, `modulo2`, `lineasmodulo2`, `jaulasmodulos2`,`serial`,`logo` FROM `centro`";
                if (db.Connect())
                {
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        centro = new Centro
                        {
                            nombre = reader.GetString(0),
                            tamaniojaula = reader.GetInt32(1),
                            camarasporjaula = reader.GetInt32(2),
                            fechaapertura = reader.GetDateTime(3),
                            jefecentro = reader.GetString(4),
                            ubicacion = reader.GetString(5),
                            fono = reader.GetString(6),
                            email = reader.GetString(7),
                            modulo1 = reader.GetString(8),
                            lineasmodulo1 = reader.GetInt32(9),
                            jaulasmodulos1 = reader.GetInt32(10),
                            modulo2 = reader.GetString(11),
                            lineasmodulo2 = reader.GetInt32(12),
                            jaulasmodulos2 = reader.GetInt32(13),
                            serial = reader.GetString(14),
                            logo = reader.GetString(15)
                        };
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception)
            {
                db.Close();
            }
            return centro;
        }

        internal String getSerial()
        {
            String serial = "";
            try
            {
                string query = "SELECT `serial` FROM `centro`";
                if (db.Connect())
                {
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        serial = reader.GetString(0);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception)
            {
                db.Close();
            }
            return serial;
        }

        internal string getLogo()
        {
            String empresa = "";
            try
            {
                string query = "SELECT `logo` FROM `centro`";
                if (db.Connect())
                {
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        empresa = reader.GetString(0);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception)
            {
                db.Close();
            }
            return empresa;
        }
    }
}
