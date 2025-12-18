using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBGrilla
    {
        DBConnection db;
        public DBGrilla()
        {
            db = new DBConnection();
        }

        public List<Grilla> getGrillas()
        {
            List<Grilla> grillas = new List<Grilla>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `columnas`, `filas`,`embeded` FROM `grilla`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader.GetInt32(4) == 0)
                        {
                            Grilla grilla = new Grilla();
                            grilla.id = reader.GetInt32(0);
                            grilla.nombre = reader.GetString(1);
                            grilla.columnas = reader.GetInt32(2);
                            grilla.filas = reader.GetInt32(3);
                            grillas.Add(grilla);
                        }
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" getGrillas " + ex);
            }
            return grillas;
        }

        internal List<Celda> getCeldas()
        {
            List<Celda> celdas = new List<Celda>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`,`idgrilla`,`prioridad`, `colini`, `rowini`, `colspan`, `rowspan`,`cuadrante` FROM `celda`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Celda celda = new Celda(null);
                        celda.id = reader.GetInt32(0);
                        celda.idgrilla = reader.GetInt32(1);
                        celda.prioridad = reader.GetInt32(2);
                        celda.colini = reader.GetInt32(3);
                        celda.rowini = reader.GetInt32(4);
                        celda.colspan = reader.GetInt32(5);
                        celda.rowspan = reader.GetInt32(6);
                        celda.iscuadrante = reader.GetInt32(7);
                        celdas.Add(celda);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception celdas " + ex);
            }
            return celdas;
        }

        internal int getLastGrilla()
        {
            int id = 0;
            if (db.Connect())
            {
                string query = "SELECT MAX(`id`) FROM `grilla` ORDER BY `id` DESC LIMIT 1";
                var cmd = new MySqlCommand(query, db.Connection);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id = reader.GetInt32(0);
                }
                reader.Close();
                db.Close();
            }
            return id;
        }

        internal void crearGrilla(Grilla grilla)
        {
            try
            {
                string query = " INSERT INTO `grilla`( `nombre`, `columnas`, `filas`, `embeded`) VALUES(?,?,?,?) ";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", grilla.nombre);
                    cmd.Parameters.AddWithValue("@columnas", grilla.columnas);
                    cmd.Parameters.AddWithValue("@filas", grilla.filas);
                    cmd.Parameters.AddWithValue("@embeded", grilla.embeded);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error create grilla" + ex);
            }

            finally
            {
                db.Close();
            }
        }



        internal int getLastCelda()
        {

            int id = 0;
            if (db.Connect())
            {
                string query = "SELECT MAX(`id`) FROM `celda` ORDER BY `id` DESC LIMIT 1";
                var cmd = new MySqlCommand(query, db.Connection);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id = reader.GetInt32(0);
                }
                reader.Close();
                db.Close();
            }
            return id;
        }

        internal void crearCelda(Celda celda)
        {
            try
            {
                string query = "INSERT INTO `celda`(`idgrilla`, `prioridad`, `cuadrante`, `colini`, `rowini`, `colspan`, `rowspan`) VALUES (?,?,?,?,?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idgrilla", celda.idgrilla);
                    cmd.Parameters.AddWithValue("@prioridad", celda.prioridad);
                    cmd.Parameters.AddWithValue("@cuadrante", celda.iscuadrante);
                    cmd.Parameters.AddWithValue("@colini", celda.colini);
                    cmd.Parameters.AddWithValue("@rowini", celda.rowini);
                    cmd.Parameters.AddWithValue("@colspan", celda.colspan);
                    cmd.Parameters.AddWithValue("@rowspan", celda.rowspan);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error create celda" + ex);
            }

            finally
            {
                db.Close();
            }
        }

        internal Boolean createConectionEmbededGrid(int idlastcelda, int idsubgrilla)
        {
            Boolean condition = false;
            try
            {
                string query = "INSERT INTO `conexion_grilla_celda`( `idgrilla`, `idcelda`) VALUES (?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idgrilla", idsubgrilla);
                    cmd.Parameters.AddWithValue("@idcelda", idlastcelda);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    condition = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error create conexion grilla embeded" + ex);
            }

            finally
            {
                db.Close();
            }
            return condition;
        }

        internal List<ConexionPantallaGrilla> getConexionPantallaGrilla()
        {
            List<ConexionPantallaGrilla> conexiones = new List<ConexionPantallaGrilla>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `displaypantalla`, `idgrilla` FROM `pantalla_grilla`  ";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ConexionPantallaGrilla conexion = new ConexionPantallaGrilla
                        {
                            id = reader.GetInt32(0),
                            displaypantalla = reader.GetString(1),
                            idgrilla = reader.GetInt32(2)
                        };
                        conexiones.Add(conexion);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception pantalla grilla " + ex);
            }
            return conexiones;
        }

        internal void updateConexionPantalaGrilla(string displaypantalla, int idnewgrilla)
        {
            try
            {
                string query = "UPDATE `pantalla_grilla` SET `idgrilla`=? WHERE `displaypantalla`=? ";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idgrilla", idnewgrilla);
                    cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error update pantalla grilla" + ex);
            }

            finally
            {
                db.Close();
            }

        }

        internal void removeConexionCamaraCeldaPantalla(string displaypantalla, int idcamara, int idcelda)
        {
            try
            {
                string query = "DELETE FROM `conexion_camara` WHERE `displaypantalla`=? AND `idcelda`=? AND `idcamara`=?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                    cmd.Parameters.AddWithValue("@idcelda", idcelda);
                    cmd.Parameters.AddWithValue("@idcamara", idcamara);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error delete stream " + ex);
            }
            finally
            {
                db.Close();
            }
        }

        internal List<Grilla> getGrillasEmbeded()
        {
            List<Grilla> grillas = new List<Grilla>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `columnas`, `filas`,`embeded` FROM `grilla`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader.GetInt32(4) == 1)
                        {
                            Grilla grilla = new Grilla();
                            grilla.id = reader.GetInt32(0);
                            grilla.nombre = reader.GetString(1);
                            grilla.columnas = reader.GetInt32(2);
                            grilla.filas = reader.GetInt32(3);
                            grilla.embeded = 1;
                            grillas.Add(grilla);
                        }
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" getGrillas embeded " + ex);
            }
            return grillas;
        }

        internal List<ConexionGrillaEmbededCelda> getConexionGrillasEmbeded()
        {
            List<ConexionGrillaEmbededCelda> conexiones = new List<ConexionGrillaEmbededCelda>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `idgrilla`, `idcelda` FROM `conexion_grilla_celda`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ConexionGrillaEmbededCelda conexion = new ConexionGrillaEmbededCelda();
                        conexion.id = reader.GetInt32(0);
                        conexion.idgrilla = reader.GetInt32(1);
                        conexion.idcelda = reader.GetInt32(2);
                        conexiones.Add(conexion);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" getGrillas conexion embeded " + ex);
            }
            return conexiones;
        }

        internal void updateConexionDisplayChanged(string actualdisplay, string displayname)
        {
            try
            {
                string query = "UPDATE `pantalla_grilla` SET `displaypantalla`=@new WHERE `displaypantalla`=@old";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@old", actualdisplay);
                    cmd.Parameters.AddWithValue("@new", displayname);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error update pantalla grilla" + ex);
            }

            finally
            {
                db.Close();
            }
        }

        internal void removeAllCamaraConection(int idcamara)
        {
            try
            {
                string query = "DELETE FROM `conexion_camara` WHERE `idcamara`=?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idcamara", idcamara);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error delete all cameras " + ex);
            }
            finally
            {
                db.Close();
            }
        }

        internal void deleteGrilla(int idgrillaselected)
        {
            try
            {
                string query = "DELETE FROM `grilla` WHERE `id`=@id";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", idgrillaselected);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error delete grilla from crud " + ex);
            }
            finally
            {
                db.Close();
            }
        }

        internal void deleteCeldasGrilla(int idgrillaselected)
        {
            try
            {
                string query = "DELETE FROM `celda` WHERE `idgrilla`=@idgrilla";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idgrilla", idgrillaselected);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error delete grilla from crud " + ex);
            }
            finally
            {
                db.Close();
            }
        }
    }

}
