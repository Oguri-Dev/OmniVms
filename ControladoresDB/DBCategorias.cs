using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBCategorias
    {
        DBConnection db;
        public DBCategorias()
        {
            db = new DBConnection();
        }

        internal void actualizarCategoria(int idsubcategoriaeditar, string subname, int idcategoria)
        {
            try
            {
                string query = "UPDATE `subcategoria` SET `idcategoria`=@idcategoria,`nombre`=@nombre  WHERE `id`=@id";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idcategoria", idcategoria);
                    cmd.Parameters.AddWithValue("@nombre", subname);
                    cmd.Parameters.AddWithValue("@id", idsubcategoriaeditar);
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

        internal Boolean crearCategoria(string nombrecategoria)
        {
            Boolean condition = false;
            try
            {
                string query = "INSERT INTO `categoria`( `nombre`) VALUES (@nombre)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombrecategoria);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
                condition = true;
            }
            catch (Exception ex)
            {
                condition = false;
                db.Close();
                Console.WriteLine(ex.Message + " error crear categoria");
            }
            return condition;
        }

        internal Boolean crearSubCategoria(string subname, int idcategoria)
        {
            Boolean condition = false;
            try
            {
                string query = "INSERT INTO `subcategoria`( `nombre`,`idcategoria`) VALUES (@nombre,@idcategoria)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", subname);
                    cmd.Parameters.AddWithValue("@idcategoria", idcategoria);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
                condition = true;
            }
            catch (Exception ex)
            {
                condition = false;
                db.Close();
                Console.WriteLine(ex.Message + " error crear sub categoria");
            }
            return condition;
        }

        internal List<Categoria> getCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre` FROM `categoria` ";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Categoria categoria = new Categoria
                        {
                            id = reader.GetInt32(0),
                            nombre = reader.GetString(1)
                        };
                        categorias.Add(categoria);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Exception get categorias " + ex);
            }
            return categorias;
        }

        internal List<Subcategoria> getSubCategorias()
        {
            List<Subcategoria> subcategorias = new List<Subcategoria>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `idcategoria`,`nombre` FROM `subcategoria` ORDER BY `idcategoria` ASC";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Subcategoria subcategoria = new Subcategoria
                        {
                            id = reader.GetInt32(0),
                            idcategoria = reader.GetInt32(1),
                            nombre = reader.GetString(2)
                        };
                        subcategorias.Add(subcategoria);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine("Exception get subcategorias " + ex);
            }
            return subcategorias;
        }

        internal void removeCategoria(int id)
        {

            try
            {
                string query = "DELETE FROM `categoria` WHERE `id`=@id";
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
                Console.WriteLine(ex.Message + " error delete categoria");
            }

        }

        internal void removeSubCategoria(int id)
        {
            try
            {
                string query = "DELETE FROM `subcategoria` WHERE `id`=@id";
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
                Console.WriteLine(ex.Message + " error delete sub categoria");
            }
        }



        internal void updateSubcategoriasNoMain(int id)
        {
            try
            {
                string query = "UPDATE `subcategoria` SET `idcategoria`=0  WHERE `idcategoria`=@id";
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
                Console.WriteLine(ex.Message + " error update sub categoria main deleted");
            }
        }


        internal void updateSubcategorias(int id, string nombre, int idcat)
        {
            try
            {
                string query = "UPDATE `subcategoria` SET `idcategoria`=@idcategoria, `nombre`=@nombre  WHERE `id`=@id";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idcategoria", idcat);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                db.Close();
                Console.WriteLine(ex.Message + " error update sub categoria ");
            }
        }
    }
}

