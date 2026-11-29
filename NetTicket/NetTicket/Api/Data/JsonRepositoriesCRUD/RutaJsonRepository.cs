using MySqlConnector;
using NetTicket.Data.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NetTicket.Api.Data.JsonRepositoriesCRUD
{
    public class RutaJsonRepository
    {
        private readonly Conexion _conexion;

        public RutaJsonRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<string>ConsultarRutasJson(string entidad)
        {
            try
            {
                await using MySqlConnection cn = _conexion.ObtenerConexion();
                await cn.OpenAsync();

                await using MySqlCommand cmd = new MySqlCommand("ConsultarRutasJson", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_Entidad", entidad);

                await using MySqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return reader.GetString("ruta");
                }

                return string.Empty;

            }catch(Exception ex)
            {
                Console.WriteLine("RutaJsonRepository ConsultarRutasJson " + ex.Message);
                throw;
            }
        }
    }
}
