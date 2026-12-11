using MySqlConnector;
using NetTicket.Data.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetTicket.Api.Data.JsonRepositoriesCRUD
{
    public class UsuarioRepositoryJson
    {
        private readonly Conexion _conexion;

        public UsuarioRepositoryJson(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<int>CreateUsuarioRepositoryJson(string nombre, string email, string area)
        {
            try
            {
                await using MySqlConnection cn = _conexion.ObtenerConexion();
                await cn.OpenAsync();

                await using MySqlCommand cmd = new MySqlCommand("UsuarioRepository_CreateJson", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Nombre", nombre);
                cmd.Parameters.AddWithValue("Email", email);
                cmd.Parameters.AddWithValue("Area", area);

                var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                return id;

            }
            catch(Exception ex)
            {
                Console.WriteLine("UsuarioRepositoryJson CreateUsuarioRepositoryJson " + ex.Message);
                throw;
            }
        }
    }
}
