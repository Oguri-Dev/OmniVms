using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;


namespace PTZManagement.ControladoresDB
{
    public class DBCamara
    {
        DBConnection db;

        public DBCamara()
        {
            db = new DBConnection();
        }

        internal List<Camara> getCamaras()
        {
            List<Camara> camaras = new List<Camara>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `ip`, `usuario`, `password`, `nombre`, `canal`, `auto`, `tipo`,`idnvr`,`idsubcategoria`,`transmisiontranscodificada` FROM `camara`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Camara camara = new Camara();
                        camara.id = reader.GetInt32(0);
                        camara.ip = reader.GetString(1);
                        camara.usuario = reader.GetString(2);
                        camara.password = reader.GetString(3);
                        camara.nombre = reader.GetString(4);
                        camara.canal = reader.GetInt32(5);
                        camara.auto = reader.GetInt32(6);
                        camara.tipo = reader.GetInt32(7);
                        camara.idnvr = reader.GetInt32(8);
                        camara.idsubcategoria = reader.GetInt32(9);
                        camara.transmisiontranscodificada=reader.GetInt32(10);
                        camaras.Add(camara);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get camaras " + ex);
            }
            return camaras;
        }

        internal Camara getLastCamara()
        {
            Camara camara = new Camara();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `ip`, `usuario`, `password`, `nombre`, `canal`, `auto`, `tipo`,`idnvr`,`idsubcategoria`,`transmisiontranscodificada` FROM `camara` ORDER BY `id` DESC LIMIT 1;";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        camara.id = reader.GetInt32(0);
                        camara.ip = reader.GetString(1);
                        camara.usuario = reader.GetString(2);
                        camara.password = reader.GetString(3);
                        camara.nombre = reader.GetString(4);
                        camara.canal = reader.GetInt32(5);
                        camara.auto = reader.GetInt32(6);
                        camara.tipo = reader.GetInt32(7);
                        camara.idnvr = reader.GetInt32(8);
                        camara.idsubcategoria = reader.GetInt32(9);
                        camara.transmisiontranscodificada = reader.GetInt32(10);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get last camara " + ex);
            }
            return camara;
        }

        internal Camara selectCamara(int id)
        {
            Camara camara = new Camara();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `ip`, `usuario`, `password`, `nombre`, `canal`, `auto`, `tipo`,`idnvr`,`idsubcategoria`,`transmisiontranscodificada` FROM `camara` WHERE `id`=?";
                    var cmd = new MySqlCommand(query, db.Connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        camara.id = reader.GetInt32(0);
                        camara.ip = reader.GetString(1);
                        camara.usuario = reader.GetString(2);
                        camara.password = reader.GetString(3);
                        camara.nombre = reader.GetString(4);
                        camara.canal = reader.GetInt32(5);
                        camara.auto = reader.GetInt32(6);
                        camara.tipo = reader.GetInt32(7);
                        camara.idnvr = reader.GetInt32(8);
                        camara.idsubcategoria = reader.GetInt32(9);
                        camara.transmisiontranscodificada = reader.GetInt32(10);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("select camara " + ex);
            }
            return camara;
        }

        internal List<Preset> getPresets(int id)
        {
            List<Preset> presets = new List<Preset>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `nombre`, `numero` FROM `preset` WHERE `idcamara`=? ORDER BY `numero`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Preset preset = new Preset();
                        presets.Add(preset);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get presets " + ex);
            }
            return presets;
        }

        internal List<ConexionCamaraCelda> getConexionCamarasCelda()
        {
            List<ConexionCamaraCelda> conexiones = new List<ConexionCamaraCelda>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `displaypantalla`, `idcamara`, `idcelda`,`overlaylock` FROM `conexion_camara`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ConexionCamaraCelda conexion = new ConexionCamaraCelda
                        {
                            id = reader.GetInt32(0),
                            displaypantalla = reader.GetString(1),
                            idcamara = reader.GetInt32(2),
                            idcelda = reader.GetInt32(3),
                            overlaylock = reader.GetInt32(4)
                        };
                        conexiones.Add(conexion);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get conexiones " + ex);
            }
            return conexiones;
        }


        internal void updateConexionCamaraCelda(string displaypantalla, int idcamara, int idoldcelda, int idcelda)
        {
            string query = "UPDATE `conexion_camara` SET `idcelda`=? WHERE `displaypantalla`=? AND `idcamara`=? AND `idcelda`=? ";
            if (db.Connect())
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@idcelda", idcelda);
                cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                cmd.Parameters.AddWithValue("@idcamara", idcamara);
                cmd.Parameters.AddWithValue("idcelda", idoldcelda);
                cmd.Connection = db.Connection;
                cmd.ExecuteNonQuery();
                db.Close();
            }
        }

        internal void createNewConexionCamaraCelda(string displaypantalla, int ididcelda, int idcamara)
        {
            string query = "INSERT INTO `conexion_camara`(`displaypantalla`, `idcamara`, `idcelda`) VALUES (?,?,?) ";
            if (db.Connect())
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                cmd.Parameters.AddWithValue("@idcamara", idcamara);
                cmd.Parameters.AddWithValue("@idcelda", ididcelda);
                cmd.Connection = db.Connection;
                cmd.ExecuteNonQuery();
                db.Close();
            }
        }

        internal void insertCamara(string nombre, string usuario, string password, string ip, int tipo, int nvr, int canal, int auto)
        {
            try
            {
                string query = "INSERT INTO `camara`(`nombre`, `usuario`, `password`, `ip`, `tipo`, `idnvr`, `canal`,`auto`) VALUES (?,?,?,?,?,?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@nvr", nvr);
                    cmd.Parameters.AddWithValue("@canal", canal);
                    cmd.Parameters.AddWithValue("@auto", auto);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Insert Camara " + ex.Message);
            }
        }


        internal void editCamara(int id, string nombre, string usuario, string password, string ip, int tipo, int nvr, int canal, int auto)
        {
            try
            {
                string query = "UPDATE `camara` SET `nombre`=?,`usuario`=?,`password`=?,`ip`=?,`tipo`=?,`idnvr`=?,`canal`=?,`auto`=?  WHERE `id` = ?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@nvr", nvr);
                    cmd.Parameters.AddWithValue("@canal", canal);
                    cmd.Parameters.AddWithValue("@auto", auto);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Update Camara " + ex.Message);
            }
        }

        internal void deleteCamara(int id)
        {
            try
            {
                string query = "DELETE FROM `camara` WHERE `id` = ?";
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
                db.Close();
                db.Close(); Console.WriteLine("Delete Camara " + ex.Message);
            }
        }

        internal void updateOverlayStatus(string displaypantalla, int idcelda, int idcamara, int v)
        {
            try
            {
                string query = "UPDATE `conexion_camara` SET `overlaylock`= ? WHERE `displaypantalla` = ? AND `idcamara`= ? AND `idcelda`= ?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@overlaylock", v);
                    cmd.Parameters.AddWithValue("@displaypantalla", displaypantalla);
                    cmd.Parameters.AddWithValue("@idcamara", idcamara);
                    cmd.Parameters.AddWithValue("@idcelda", idcelda);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Update Camara " + ex.Message);
            }
        }

        internal void updateConexionCamaraCeldaDisplay(string displayname, string v)
        {
            try
            {
                string query = "UPDATE `conexion_camara` SET `displaypantalla` =@new WHERE `displaypantalla` =@old";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@old", displayname);
                    cmd.Parameters.AddWithValue("@new", v);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Update display " + ex.Message);
            }
        }

        internal void updateCategoriaCamara(int idcamaracategoria, int valuecombo)
        {
            try
            {
                string query = "UPDATE `camara` SET `idsubcategoria` =@new WHERE `id` =@idcamara";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idcamara", idcamaracategoria);
                    cmd.Parameters.AddWithValue("@new", valuecombo);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Update display " + ex.Message);
            }
        }

        internal Camara getCamaraById(int idcamara)
        {
            Camara camara = new Camara();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `ip`, `usuario`, `password`, `nombre`, `canal`,`idnvr` FROM `camara` WHERE `id`=" + idcamara;
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        camara.id = idcamara;
                        camara.ip = reader.GetString(0);
                        camara.usuario = reader.GetString(1);
                        camara.password = reader.GetString(2);
                        camara.nombre = reader.GetString(3);
                        camara.canal = reader.GetInt32(4);
                        camara.idnvr = reader.GetInt32(5);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("get camara b id " + ex);
            }
            return camara;
        }
    }
}
