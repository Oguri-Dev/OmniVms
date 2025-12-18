using MySql.Data.MySqlClient;
using PTZManagement.Componentes;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBDispositivos
    {
        DBConnection db;

        public DBDispositivos()
        {
            db = new DBConnection();
        }

        internal List<Dispositivo> getDispositivos()
        {
            List<Dispositivo> dispositivos = new List<Dispositivo>();

            try
            {
                if (db.Connect())
                {
                    string query = "SELECT * FROM `dispositivo`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Dispositivo dispositivo = new Dispositivo
                        {
                            id = reader.GetInt32(0),
                            ip = reader.GetString(1),
                            nombre = reader.GetString(2)


                        };
                        dispositivos.Add(dispositivo);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Lista Dispositivos Ethernet " + ex);
            }
            return dispositivos;
        }

        internal void insertDispositivo(string ip, string nombre)
        {
            try
            {
                string query = "INSERT INTO `dispositivo`(`ip`, `nombre`) VALUES (?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Insert Dispositivos Ethernet" + ex.Message);
            }
        }

        internal void updateDispositivo(int id, string ip, string nombre)
        {
            try
            {
                string query = "UPDATE `dispositivo` SET `nombre`=?,`ip`=? WHERE `id`=?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Update Dispositivos Ethernet " + ex.Message);
            }
        }

        internal void deleteDispositivo(int id)
        {
            try
            {
                string query = "DELETE FROM `dispositivo` WHERE `id` = ?";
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
                Console.WriteLine("Delete Dispositivos Ethernet " + ex.Message);
            }
        }
    }
}
