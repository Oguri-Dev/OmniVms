using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PTZManagement.ControladoresDB
{
    internal class DBNVR
    {
        DBConnection db;
        public DBNVR()
        {
            db = new DBConnection();
        }
        internal List<Nvr> getNvrs()
        {
            List<Nvr> nvrs = new List<Nvr>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `ip`, `usuario`, `password`, `canales` FROM `nvr` ORDER By `id` Desc ";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Nvr nvr = new Nvr
                        {
                            id = reader.GetInt32(0),
                            nombre = reader.GetString(1),
                            ip = reader.GetString(2),
                            usuario = reader.GetString(3),
                            password = reader.GetString(4),
                            canales = reader.GetInt32(5)

                        };
                        nvrs.Add(nvr);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("get nvrs " + ex);
            }
            return nvrs;
        }

        internal void insertNVR(string nombre, string usuario, string contrasena, string ip, int cantcanales)
        {
            try
            {
                string query = "INSERT INTO `nvr`(`nombre`, `usuario`, `password`, `ip`,  `canales`) VALUES (?,?,?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@password", contrasena);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@canales", cantcanales);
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

        internal void updateNVR(int id, string nombre, string usuario, string contrasena, string ip, int cantcanales)
        {
            try
            {
                string query = "UPDATE `nvr` SET `nombre`=@nombre,`ip`=@ip,`usuario`=@usuario,`password`=@password,`canales`=@canales WHERE `id`=@id";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@password", contrasena);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@canales", cantcanales);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Update NVR " + ex.Message);
            }
        }

        internal void deleteNVR(int id)
        {
            try
            {
                string query = "DELETE FROM `nvr` WHERE `id` = ?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Delete NVR " + ex.Message);
            }
        }

        internal Nvr selectNVR(int id)
        {
            Nvr nvr = new Nvr();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `nombre`, `ip`, `usuario`, `password`, `canales` FROM `nvr` WHERE `id`=?";
                    var cmd = new MySqlCommand(query, db.Connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        nvr.nombre = reader.GetString(0);
                        nvr.ip = reader.GetString(1);
                        nvr.usuario = reader.GetString(2);
                        nvr.password = reader.GetString(3);
                        nvr.canales = reader.GetInt32(4);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Select NVR " + ex);
            }
            return nvr;
        }

        internal Nvr getLastNVR()
        {
            Nvr nvr = new Nvr();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `usuario`, `password`,`ip`, `canales` FROM `nvr` ORDER BY `id` DESC LIMIT 1;";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        nvr.id = reader.GetInt32(0);
                        nvr.nombre = reader.GetString(1);
                        nvr.usuario = reader.GetString(2);
                        nvr.password = reader.GetString(3);
                        nvr.ip = reader.GetString(4);
                        nvr.canales = reader.GetInt32(5);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Get last NVR " + ex);
            }
            return nvr;
        }

        internal Nvr getNvrById(int idnvr)
        {
            Nvr nvr = new Nvr();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `usuario`, `password`,`ip` FROM `nvr` WHERE `id`=" + idnvr;
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        nvr.id = idnvr;
                        nvr.usuario = reader.GetString(0);
                        nvr.password = reader.GetString(1);
                        nvr.ip = reader.GetString(2);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Get last NVR " + ex);
            }
            return nvr;
        }

        internal void guardarLatencia(string ip, string nombrenvr, int latenciaAcumulada)
        {
            try
            {
                string query = "INSERT INTO `historico_estado_conexion`( `ipnvr`, `latencia`) VALUES (?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@ipnvr", ip);
                    cmd.Parameters.AddWithValue("@latencia", latenciaAcumulada);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Insert NVR latencia " + ex.Message);
            }

        }

        internal void guardarDesconexion(string ip, string nombrenvr, string status)
        {
            try
            {
                string query = "INSERT INTO `historico_desconexiones`( `ipnvr`, `nombrenvr`, `estado`) VALUES (?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@ipnvr", ip);
                    cmd.Parameters.AddWithValue("@nombrenvr", nombrenvr);
                    cmd.Parameters.AddWithValue("@estado", status);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Insert NVR desconexion " + ex.Message);
            }
        }
    }
}