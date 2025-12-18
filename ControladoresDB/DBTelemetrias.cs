using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBTelemetrias
    {
        DBConnection db;
        public DBTelemetrias()
        {
            db = new DBConnection();
        }

        internal List<Telemetria> getTelemetriasCelda(int idcelda, string displaypantalla)
        {
            List<Telemetria> telemetrias = new List<Telemetria>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `tipo`, `nombre`, `nombrevalor`, `origen`, `nombrevariable`, `ruta`, `usuario`, `password`, `xpercentage`, `ypercentage`,`fuente`, `tamaño`, `colorfuente`, `colorfondo`, `estilo` FROM `telemetria_celda` WHERE `displaypantalla`= '" + displaypantalla + "' AND `idcelda`=" + idcelda;
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Telemetria telemetria = new Telemetria
                        {
                            id = reader.GetInt32(0),
                            idtipo = reader.GetInt32(1),
                            nombre = reader.GetString(2),
                            nombrevalor = reader.GetString(3),
                            origen = reader.GetString(4),
                            nombrevariable = reader.GetString(5),
                            ruta = reader.GetString(6),
                            usuario = reader.GetString(7),
                            password = reader.GetString(8),
                            displaypantalla = displaypantalla,
                            idcelda = idcelda,
                            fuente = reader.GetString(11),
                            tamaño = reader.GetInt32(12),
                            colorfuente = reader.GetString(13),
                            colorfondo = reader.GetString(14),
                            estilo = reader.GetString(15)
                        };
                        telemetrias.Add(telemetria);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("get telemetrias celda " + ex);
                db.Close();
            }
            return telemetrias;
        }

        internal int getIdConexionCamaraPantalla(int idcamara, int idcelda, int idpantalla)
        {
            int id = 0;
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id` FROM `conexion_camara` WHERE `idpantalla`= " + idpantalla + " AND `idcamara`= " + idcamara + " AND `idcelda`= " + idcelda;
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        id = reader.GetInt32(0);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("get idconexion " + ex);
                db.Close();
            }
            return id;
        }

        internal List<Telemetria> getTelemetriasPantalla(string displaypantalla)
        {
            List<Telemetria> telemetrias = new List<Telemetria>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `tipo`, `nombre`, `nombrevalor`, `origen`, `nombrevariable`, `ruta`, `usuario`, `password`, `xpercentage`, `ypercentage`,`estado`,`idcelda`,`fuente`, `tamaño`, `colorfuente`, `colorfondo`, `estilo` FROM `telemetria_celda` WHERE `displaypantalla`= ?";
                    var cmd = new MySqlCommand(query, db.Connection);
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Telemetria telemetria = new Telemetria
                        {
                            id = reader.GetInt32(0),
                            idtipo = reader.GetInt32(1),
                            nombre = reader.GetString(2),
                            nombrevalor = reader.GetString(3),
                            origen = reader.GetString(4),
                            nombrevariable = reader.GetString(5),
                            ruta = reader.GetString(6),
                            usuario = reader.GetString(7),
                            password = reader.GetString(8),
                            xpercentage = reader.GetInt32(9),
                            ypercentage = reader.GetInt32(10),
                            estado = reader.GetInt32(11),
                            idcelda = reader.GetInt32(12),
                            fuente = reader.GetString(13),
                            tamaño = reader.GetInt32(14),
                            colorfuente = reader.GetString(15),
                            colorfondo = reader.GetString(16),
                            estilo = reader.GetString(17),
                            displaypantalla = displaypantalla
                        };
                        telemetrias.Add(telemetria);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get telemetria pantalla " + ex);
            }
            return telemetrias;
        }

        internal void updatePosicionTelemetria(int id, int xpercentage, int ypercentage)
        {
            string query = "UPDATE `telemetria_celda` SET `xpercentage`=?,`ypercentage`=? WHERE `id`=?";
            try
            {
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@xpercentage", xpercentage);
                    cmd.Parameters.AddWithValue("@ypercentage", ypercentage);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception)
            {
                db.Close();
            }
        }

        internal void guardarTelemetria(Telemetria telemetria)
        {
            try
            {
                string query = "INSERT INTO `telemetria_celda`(`idcelda`, `displaypantalla`, `tipo`, `nombre`, `nombrevalor`, `origen`, `nombrevariable`, `ruta`, `usuario`, `password`,`estado`,`xpercentage`,`fuente`, `tamaño`, `colorfuente`, `colorfondo`, `estilo`) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@idcelda", telemetria.idcelda);
                    cmd.Parameters.AddWithValue("@displaypantalla", telemetria.displaypantalla);
                    cmd.Parameters.AddWithValue("@tipo", telemetria.idtipo);
                    cmd.Parameters.AddWithValue("@nombre", telemetria.nombre);
                    cmd.Parameters.AddWithValue("@nombrevalor", telemetria.nombrevalor);
                    cmd.Parameters.AddWithValue("@origen", telemetria.origen);
                    cmd.Parameters.AddWithValue("@nombrevariable", telemetria.nombrevariable);
                    cmd.Parameters.AddWithValue("@ruta", telemetria.ruta);
                    cmd.Parameters.AddWithValue("@usuario", telemetria.usuario);
                    cmd.Parameters.AddWithValue("@password", telemetria.password);
                    cmd.Parameters.AddWithValue("@estado", 1);
                    cmd.Parameters.AddWithValue("@xpercentage", telemetria.xpercentage);
                    cmd.Parameters.AddWithValue("@fuente", "Segoe UI");
                    cmd.Parameters.AddWithValue("@tamaño", 9);
                    cmd.Parameters.AddWithValue("@colorfuente", "255,255,255,255");
                    cmd.Parameters.AddWithValue("@colorfondo", "255,32,32,32");
                    cmd.Parameters.AddWithValue("@estilo", "Normal");
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Insert new telemetria celda " + ex.Message);
            }
        }

        internal void deleteTelemetria(int ideliminar)
        {
            try
            {
                string query = "DELETE FROM `telemetria_celda` WHERE `id`=?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@id", ideliminar);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception)
            {

                db.Close();
            }

        }

        internal void updateTelemetria(Telemetria telemetria)
        {
            try
            {
                string query = "UPDATE `telemetria_celda` SET `nombre`=?,`tipo`=?,`nombrevalor`=?,`origen`=?,`ruta`=?,`nombrevariable`=?,`usuario`=?,`password`=?,`xpercentage`=? WHERE `id`=?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@nombre", telemetria.nombre);
                    cmd.Parameters.AddWithValue("@tipo", telemetria.idtipo);
                    cmd.Parameters.AddWithValue("@nombrevalor", telemetria.nombrevalor);
                    cmd.Parameters.AddWithValue("@origen", telemetria.origen);
                    cmd.Parameters.AddWithValue("@ruta", telemetria.ruta);
                    cmd.Parameters.AddWithValue("@nombrevariable", telemetria.nombrevariable);
                    cmd.Parameters.AddWithValue("@usuario", telemetria.usuario);
                    cmd.Parameters.AddWithValue("@password", telemetria.password);
                    cmd.Parameters.AddWithValue("@xpercentage", telemetria.xpercentage);
                    cmd.Parameters.AddWithValue("@id", telemetria.id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception)
            {
                db.Close();
            }
        }



        internal void updateEstadoTelemetria(int idcelda, string displaypantalla, int estado)
        {
            try
            {
                string query = "UPDATE `telemetria_celda` SET `estado`=? WHERE `idcelda`=? AND `displaypantalla`=?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@idcelda", idcelda);
                    cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception)
            {
                db.Close();
            }
        }

        internal void updateDisplayTelemetria(string displayname, string v)
        {
            try
            {
                string query = "UPDATE `telemetria_celda` SET `displaypantalla`=@new WHERE `displaypantalla`=@old";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@old", displayname);
                    cmd.Parameters.AddWithValue("@new", v);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception)
            {
                Console.WriteLine("error update telemetrua aaas");
                db.Close();
            }
        }

        internal void updateTelemetriaEstilo(int id, string fuente, string estilo, int tamaño, string colorfuente, string colorfondo)
        {
            try
            {
                string query = "UPDATE `telemetria_celda` SET `fuente`=@fuente, `tamaño`=@tamaño, `colorfuente`=@colorfuente, `colorfondo`=@colorfondo, `estilo`=@estilo WHERE `id`=@id";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandText = query
                    };
                    cmd.Parameters.AddWithValue("@fuente", fuente);
                    cmd.Parameters.AddWithValue("@tamaño", tamaño);
                    cmd.Parameters.AddWithValue("@colorfuente", colorfuente);
                    cmd.Parameters.AddWithValue("@colorfondo", colorfondo);
                    cmd.Parameters.AddWithValue("@estilo", estilo);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception)
            {
                Console.WriteLine("error update estilo telemetria");
                db.Close();
            }
        }
    }
}
