using ClinicaDental.Models;
using Microsoft.Data.SqlClient;

namespace ClinicaDental.DAO
{
    public class UsuarioDAO
    {

        private string cad_cnx;

        public UsuarioDAO(IConfiguration config)
        {
            cad_cnx = config.GetConnectionString("cn1")!;
        }

        // Método que busca un usuario en la base de datos por username
        public Usuario? ObtenerUsuario(string username)
        {
            Usuario? user = null;

            SqlDataReader dr = SqlHelper.ExecuteReader(cad_cnx, "pa_login_usuario", username);

            if (dr.Read())
            {
                user = new Usuario()
                {
                    Id = dr.GetInt32(0),
                    Username = dr.GetString(1),
                    PasswordHash = dr.GetString(2),
                    Rol = dr.GetString(3),
                    Activo = dr.GetBoolean(4)

                };
            } dr.Close();

            return user;
        }



        public void RegistrarUsuario(Usuario user)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                using (SqlCommand cmd = new SqlCommand("pa_registrar_usuario", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@idRol", user.IdRol);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                using (SqlCommand cmd = new SqlCommand("pa_listar_usuarios", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cn.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new Usuario()
                        {
                            Id = dr.GetInt32(0),
                            Username = dr.GetString(1),
                            Rol = dr.GetString(2),
                            Activo = dr.GetBoolean(3)
                        });
                    }

                    dr.Close();
                }
            }

            return lista;
        }


        public Usuario? ObtenerPorId(int id)
        {
            Usuario? user = null;

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                using (SqlCommand cmd = new SqlCommand("pa_obtener_usuario_por_id", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            user = new Usuario()
                            {
                                Id = dr.GetInt32(0),
                                Username = dr.GetString(1),
                                PasswordHash = dr.GetString(2),
                                IdRol = dr.GetInt32(3),
                                Rol = dr.GetString(4),
                                Activo = dr.GetBoolean(5)
                            };
                        }
                    }
                }
            }

            return user;
        }


        public void ActualizarUsuario(Usuario usuario)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                using (SqlCommand cmd = new SqlCommand("pa_actualizar_usuario", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", usuario.Id);
                    cmd.Parameters.AddWithValue("@username", usuario.Username);
                    cmd.Parameters.AddWithValue("@passwordHash", usuario.PasswordHash);
                    cmd.Parameters.AddWithValue("@idRol", usuario.IdRol);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void CambiarEstadoUsuario(int id, bool activo)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                using (SqlCommand cmd = new SqlCommand("pa_cambiar_estado_usuario", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@activo", activo);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
