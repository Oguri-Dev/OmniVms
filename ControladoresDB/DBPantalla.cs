using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBPantalla
    {
        DBConnection db;
        public DBPantalla()
        {
            db = new DBConnection();
        }

        public List<Pantalla> getPantallas()
        {
            List<Pantalla> pantallas = new List<Pantalla>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `tipo`, `boundx`, `boundy`,`activa`,`displaypantalla` FROM `pantalla`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Pantalla pantalla = new Pantalla();
                        pantalla.id = reader.GetInt32(0);
                        pantalla.nombre = reader.GetString(1);
                        pantalla.tipo = reader.GetInt32(2);
                        pantalla.boundx = reader.GetInt32(3);
                        pantalla.boundy = reader.GetInt32(4);
                        pantalla.activa = reader.GetInt32(5);
                        pantalla.displaypantalla = reader.GetString(6);
                        pantallas.Add(pantalla);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return pantallas;
        }

        internal void guardarPantalla(Pantalla pantalla)
        {
            try
            {
                if (db.Connect())
                {
                    MySqlCommand comm = db.Connection.CreateCommand();
                    comm.CommandText = "INSERT INTO `pantalla`(`tipo`, `boundx`, `boundy`, `activa`, `estadoinicial`,`displaypantalla`) VALUES (@tipo, @boundx, @boundy, @activa, @estadoinicial, @displaypantalla)";
                    comm.Parameters.AddWithValue("@tipo", pantalla.tipo);
                    comm.Parameters.AddWithValue("@boundx", pantalla.boundx);
                    comm.Parameters.AddWithValue("@boundy", pantalla.boundy);
                    comm.Parameters.AddWithValue("@activa", pantalla.activa);
                    comm.Parameters.AddWithValue("@estadoinicial", pantalla.estadoini);
                    comm.Parameters.AddWithValue("@displaypantalla", pantalla.displaypantalla);
                    comm.ExecuteNonQuery();
                }
                db.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("error insert new pantalla " + ex);
            }
        }

        internal string getLastIdPantalla()
        {
            string display = "";
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `displaypantalla`  FROM `pantalla` ORDER BY `id` DESC LIMIT 1";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        display = reader.GetString(0);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Error geting las pantalla id " + ex);
            }
            return display;
        }

        internal void updateActiva(string displaypantalla, int activa)
        {

            try
            {
                if (db.Connect())
                {
                    try
                    {
                        MySqlCommand comm = db.Connection.CreateCommand();
                        comm.CommandText = "UPDATE `pantalla` SET `activa`=@activa  WHERE `displaypantalla`=@displaypantalla";
                        comm.Parameters.AddWithValue("@activa", activa);
                        comm.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                        comm.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                    }
                    finally
                    {
                        db.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("error update activa  pantalla " + ex);
            }
        }

        internal void updatePantalla(Pantalla pantalla)
        {
            try
            {
                if (db.Connect())
                {
                    try
                    {
                        MySqlCommand comm = db.Connection.CreateCommand();
                        comm.CommandText = "UPDATE `pantalla` SET `activa`=@activa,`boundx`=@boundx,`boundy`=@boundy,`estadoinicial`=1,`displaypantalla`=@displaypantalla  WHERE `tipo`=@tipo";
                        comm.Parameters.AddWithValue("@activa", 1);
                        comm.Parameters.AddWithValue("@boundx", pantalla.boundx);
                        comm.Parameters.AddWithValue("@boundy", pantalla.boundy);
                        comm.Parameters.AddWithValue("@estadoinicial", 1);
                        comm.Parameters.AddWithValue("@displaypantalla", pantalla.displaypantalla);
                        comm.Parameters.AddWithValue("@tipo", 1);
                        comm.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                    }
                    finally
                    {
                        db.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error update activa  pantalla " + ex);
                db.Close();
            }
        }

        internal void deletePantallasFromPrimaryChanged(string screendisplay)
        {
            try
            {
                if (db.Connect())
                {
                    try
                    {
                        MySqlCommand comm = db.Connection.CreateCommand();
                        comm.CommandText = "DELETE FROM `pantalla` WHERE `displaypantalla`=@displaypantalla AND `tipo`=@tipo";
                        comm.Parameters.AddWithValue("@displaypantalla", screendisplay);
                        comm.Parameters.AddWithValue("@tipo", 2);
                        comm.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                    }
                    finally
                    {
                        db.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deletePantallasFromPrimaryChanged:" + ex.Message);
                db.Close();
            }
        }

        internal bool checkPantallaExists(string displayname)
        {
            Boolean display = false;
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`  FROM `pantalla` WHERE `displaypantalla`=@displaypantalla";
                    var cmd = new MySqlCommand(query, db.Connection);
                    cmd.Parameters.AddWithValue("@displaypantalla", displayname);
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        if (id != 0)
                        {
                            //ya existe una pantalla con esa salida
                            display = true;
                        }
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error geting las pantalla id " + ex);
                db.Close();
            }
            return display;
        }

        internal void updatePantallaDisplay(string displayname, string v)
        {
            try
            {
                if (db.Connect())
                {
                    try
                    {
                        MySqlCommand comm = db.Connection.CreateCommand();
                        comm.CommandText = "UPDATE `pantalla` SET `displaypantalla`=@new WHERE `displaypantalla`=@old";
                        comm.Parameters.AddWithValue("@old", displayname);
                        comm.Parameters.AddWithValue("@new", v);
                        comm.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                    }
                    finally
                    {
                        db.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error update   pantalla display" + ex);
                db.Close();
            }
        }
    }
}
