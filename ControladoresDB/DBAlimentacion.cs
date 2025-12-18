using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBAlimentacion
    {
        public DBConnection db;

        public DBAlimentacion()
        {
            db = new DBConnection();
        }
        public DBAlimentacion(DBConnection db)
        {
            this.db = db;
        }

        public List<Linea> getLineas()
        {
            List<Linea> lineas = new List<Linea>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `direccionpocisionselectora`, `direccionestadoselectora`, `direccionestadodoser` FROM `linea`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Linea linea = new Linea();
                        linea.id = reader.GetInt32(0);
                        linea.nombre = reader.GetString(1);
                        linea.direccionpocisionselectora = reader.GetInt32(2);
                        linea.direccionestadoselectora = reader.GetInt32(3);
                        linea.direccionestadodoser = reader.GetInt32(4);
                        linea.estado = 1;
                        lineas.Add(linea);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get lineas db " + ex);
            }
            return lineas;
        }

        public List<Jaula> getJaulas()
        {
            List<Jaula> jaulas = new List<Jaula>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `idlinea`, `salidaselectora`, `habilitada` FROM `jaula`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Jaula jaula = new Jaula();
                        jaula.id = reader.GetInt32(0);
                        jaula.nombre = reader.GetString(1);
                        jaula.idlinea = reader.GetInt32(2);
                        jaula.salidaselectora = reader.GetInt32(3);
                        jaula.habilitada = reader.GetInt32(4);
                        jaulas.Add(jaula);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get jaulas db " + ex);
            }
            return jaulas;
        }

        public List<Selector> getSelectoras()
        {
            List<Selector> selectoras = new List<Selector>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`,  `idlinea`,`posicionactual`, `salidaselectora` FROM `selectora`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Selector selector = new Selector();
                        selector.id = reader.GetInt32(0);
                        selector.idlinea = reader.GetInt32(1);
                        selector.posicionactual = reader.GetInt32(2);
                        selector.salidasselectora = reader.GetInt32(3);
                        selectoras.Add(selector);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get selectoras db " + ex);
            }
            return selectoras;
        }

        internal List<ConexionCamaraLineaJaula> getConexionesCamaraLineaJaula()
        {
            List<ConexionCamaraLineaJaula> conexiones = new List<ConexionCamaraLineaJaula>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `idcamara`, `idlinea`, `idjaula`, `preset` FROM `conexion_camara_linea_jaula`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ConexionCamaraLineaJaula conexion = new();
                        conexion.id = reader.GetInt32(0);
                        conexion.idcamara = reader.GetInt32(1);
                        conexion.idlinea = reader.GetInt32(2);
                        conexion.idjaula = reader.GetInt32(3);
                        conexion.preset = reader.GetInt32(4);
                        conexiones.Add(conexion);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get conexion camara linea jaula db " + ex);
            }
            return conexiones;
        }

        internal void updateEstadoSelectora(int idlinea, int posicionselectora, int estadoselectora)
        {
            try
            {
                string query = "UPDATE `selectora` SET `posicionactual`=@posicionactual,`estado`=@estado WHERE `idlinea`=@idlinea";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@posicionactual", posicionselectora);
                    cmd.Parameters.AddWithValue("@estado", estadoselectora);
                    cmd.Parameters.AddWithValue("@idlinea", idlinea);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error update selectora " + ex);
            }
        }

        internal void updateDoserMovimiento(int idlinea, int dosermovimiento)
        {
            try
            {
                string query = "UPDATE `linea` SET `estadodoser`=@estadodoser WHERE `idlinea`=@idlinea";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@estadodoser", dosermovimiento);
                    cmd.Parameters.AddWithValue("@idlinea", idlinea);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error update estado doser linea " + ex);
            }
        }

        internal List<Linea> getDataAlimentacionLinea()
        {
            List<Linea> lineas = new List<Linea>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`,`estadodoser`  FROM `linea`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Linea linea = new Linea();
                        linea.id = reader.GetInt32(0);
                        linea.estado = reader.GetInt32(1);
                        lineas.Add(linea);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get lineas db ex " + ex);
            }
            return lineas;
        }

        internal List<Selector> getDataAlimentacionSelectoras()
        {
            List<Selector> selectoras = new List<Selector>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`,`idlinea`, `posicionactual` FROM `selectora`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Selector selector = new Selector();
                        selector.id = reader.GetInt32(0);
                        selector.idlinea = reader.GetInt32(1);
                        selector.posicionactual = reader.GetInt32(2);
                        selectoras.Add(selector);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get selectoras db ex " + ex);
            }
            return selectoras;
        }
    }
}
