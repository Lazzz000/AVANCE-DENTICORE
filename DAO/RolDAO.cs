using ClinicaDental.Models;
using Microsoft.Data.SqlClient;


namespace ClinicaDental.DAO
{
    public class RolDAO
    {
        private readonly string cad_cnx;

        public RolDAO(IConfiguration config)
        {
            cad_cnx = config.GetConnectionString("cn1")!;
        }

        public List<Rol> ListarRoles()
        {
            var lista = new List<Rol>();

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                using (SqlCommand cmd = new SqlCommand("pa_listar_roles", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Rol
                            {
                                IdRol = dr.GetInt32(0),
                                Nombre = dr.GetString(1)
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}
