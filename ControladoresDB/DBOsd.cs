using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBOsd
    {
        DBConnection db;

        public DBOsd() { db = new DBConnection(); }
        internal List<Osd> getOsds()
        {
            List<Osd> osds = new List<Osd>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `texto`, `id_camara`, `activo`, `x`, `y`,`fuente`,`estilo`,`tamaño`,`colorfuente`,`colorfondo` FROM `osd`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Osd osd = new Osd();
                        osd.id = reader.GetInt32(0);
                        osd.texto = reader.GetString(1);
                        osd.id_camara = reader.GetInt32(2);
                        osd.activo = reader.GetBoolean(3);
                        osd.x = reader.GetInt32(4);
                        osd.y = reader.GetInt32(5);
                        osd.fuente = reader.GetString(6);
                        osd.estilo = reader.GetString(7);
                        osd.tamaño = reader.GetInt32(8);
                        osd.colorfuente = reader.GetString(9);
                        osd.colorfondo = reader.GetString(10);
                        osds.Add(osd);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Get Osd " + ex);
            }
            return osds;
        }
        internal void insertOsd(string texto, int id_camara, bool activo, int x, int y)
        {
            try
            {
                string query = "INSERT INTO `osd`( `texto`, `id_camara`, `activo`, `x`, `y`, `fuente`, `tamaño`, `colorfuente`, `colorfondo`, `estilo`) VALUES (?,?,?,?,?,?,?,?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@texto", texto);
                    cmd.Parameters.AddWithValue("@id_camara", id_camara);
                    cmd.Parameters.AddWithValue("@activo", activo);
                    cmd.Parameters.AddWithValue("@x", x);
                    cmd.Parameters.AddWithValue("@y", y);
                    cmd.Parameters.AddWithValue("@fuente", "Segoe UI");
                    cmd.Parameters.AddWithValue("@tamaño", 9);
                    cmd.Parameters.AddWithValue("@colorfuente", "255,255,255,255");
                    cmd.Parameters.AddWithValue("@colorfondo", "255,0,0,0");
                    cmd.Parameters.AddWithValue("@estilo", "Normal");
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Insert NVR " + ex.Message);
            }
        }

        internal void updateColorFondo(int idosd, string colorname)
        {
            try
            {
                if (db.Connect())
                {
                    string query = "UPDATE `osd` SET  `colorfondo`= @colorfondo WHERE `id`= @id";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@colorfondo", colorname);
                    cmd.Parameters.AddWithValue("@id", idosd);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error Update Osd " + ex);
            }
            db.Close();
        }

        internal void updateColorFuente(int idosd, string colorname)
        {
            try
            {
                if (db.Connect())
                {
                    string query = "UPDATE `osd` SET  `colorfuente`= @colorfuente WHERE `id`= @id";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@colorfuente", colorname);
                    cmd.Parameters.AddWithValue("@id", idosd);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error Update Osd " + ex);
            }
            db.Close();
        }

        internal void updateEstadoOsd(int id, Boolean estado)
        {
            try
            {
                if (db.Connect())
                {
                    string query = "UPDATE `osd` SET  `activo`= @activo WHERE `id`= @id";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@activo", estado);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error Update Osd " + ex);
            }
            db.Close();
        }


        internal void updateOsd(int id, string texto, bool activo, int x, int y, string fuente, string estilo, int tamaño, string colorfuente, string colorfondo)
        {
            try
            {
                if (db.Connect())
                {
                    string query = "UPDATE `osd` SET `texto`=@texto, `activo`= @activo, `x`=@x, `y`=@y ,`fuente`=@fuente,`estilo`=@estilo,`tamaño`=@tamaño,`colorfuente`=@colorfuente,`colorfondo`=@colorfondo WHERE `id`= @id";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@texto", texto);
                    cmd.Parameters.AddWithValue("@activo", activo);
                    cmd.Parameters.AddWithValue("@x", x);
                    cmd.Parameters.AddWithValue("@y", y);
                    cmd.Parameters.AddWithValue("@fuente", fuente);
                    cmd.Parameters.AddWithValue("@estilo", estilo);
                    cmd.Parameters.AddWithValue("@tamaño", tamaño);
                    cmd.Parameters.AddWithValue("@colorfuente", colorfuente);
                    cmd.Parameters.AddWithValue("@colorfondo", colorfondo);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error Update Osd " + ex);
            }
            db.Close();
        }

        internal void updateOsdPosition(int idosd, int x, int y)
        {
            try
            {
                if (db.Connect())
                {
                    string query = "UPDATE `osd` SET `x`=@x, `y`=@y WHERE `id`= @id";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@x", x);
                    cmd.Parameters.AddWithValue("@y", y);
                    cmd.Parameters.AddWithValue("@id", idosd);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error Update posicion Osd " + ex);
            }
            db.Close();
        }




    }
}
