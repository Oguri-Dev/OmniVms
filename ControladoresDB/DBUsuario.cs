using MySql.Data.MySqlClient;
using PTZManagement.Clases;
using PTZManagement.Conexiones;
using System;
using System.Collections.Generic;

namespace PTZManagement.ControladoresDB
{
    internal class DBUsuario
    {
        DBConnection db;

        public DBUsuario()
        {
            db = new DBConnection();
        }

        internal Usuario getUsuario(string nombre, string contrasena)
        {
            Usuario usuario = new Usuario();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `nombre`, `id_rol` FROM `usuario` WHERE nombre='" + nombre + "' AND contrasena='" + contrasena + "'";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        usuario.nombre = reader.GetString(0);
                        usuario.idTipo = reader.GetInt32(1);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Get Usuario :" + ex.Message);
            }
            return usuario;
        }

        internal List<Usuario> getListaUsuarios()
        {
            List<Usuario> lista_usuarios = new List<Usuario>();
            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `contrasena`, `correo`, `id_rol` FROM `usuario`";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Usuario usuario = new Usuario
                        {
                            id = reader.GetInt32(0),
                            nombre = reader.GetString(1),
                            contrasena = reader.GetString(2),
                            correo = reader.GetString(3),
                            idTipo = reader.GetInt32(4),
                        };
                        lista_usuarios.Add(usuario);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("get lista usuarios: " + ex);
            }
            return lista_usuarios;
        }

        internal List<TipoUsuario> getTipoUsuario()
        {
            List<TipoUsuario> tiposusuarios = new List<TipoUsuario>();

            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre` FROM rol";
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        TipoUsuario tipousuario = new TipoUsuario
                        {
                            id = reader.GetInt32(0),
                            nombre = reader.GetString(1)
                        };
                        tiposusuarios.Add(tipousuario);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("get TipoUsuarios: " + ex);
            }


            return tiposusuarios;
        }

        internal Usuario selectUsuario(int id)
        {
            Usuario usuario = new Usuario();

            try
            {
                if (db.Connect())
                {
                    string query = "SELECT `id`, `nombre`, `contrasena`, `correo`, `id_rol` FROM `usuario` WHERE `id`=" + id;
                    var cmd = new MySqlCommand(query, db.Connection);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        usuario.id = reader.GetInt32(0);
                        usuario.nombre = reader.GetString(1);
                        usuario.contrasena = reader.GetString(2);
                        usuario.correo = reader.GetString(3);
                        usuario.idTipo = reader.GetInt32(4);
                    }
                    reader.Close();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("select usuario " + ex);
            }
            return usuario;
        }


        internal void insertUsuario(string nombre, string contrasena, string correo, int id_rol)
        {
            try
            {
                string query = "INSERT INTO `usuario` (`nombre`, `contrasena`, `correo`, `id_rol`) VALUES (?,?,?,?)";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);
                    cmd.Parameters.AddWithValue("@correo", correo);
                    cmd.Parameters.AddWithValue("@id_tipo", id_rol);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Insert Usuario " + ex.Message);
            }
        }

        internal void editUsuario(int id, string nombre, string contrasena, string correo, int id_rol)
        {
            try
            {
                string query = "UPDATE `usuario` SET `nombre`= ?,`contrasena`= ?,`correo`= ?,`id_rol`= ? WHERE `id` = ?";
                if (db.Connect())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);
                    cmd.Parameters.AddWithValue("@correo", correo);
                    cmd.Parameters.AddWithValue("@id_tipo", id_rol);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection = db.Connection;
                    cmd.ExecuteNonQuery();
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Update Usuario " + ex.Message);
            }
        }

        internal void deleteUsuario(int id)
        {
            try
            {
                string query = "DELETE FROM `usuario` WHERE `id` = ?";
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
                Console.WriteLine("Delete Usuario.... " + ex.Message);
            }
        }

    }
}
