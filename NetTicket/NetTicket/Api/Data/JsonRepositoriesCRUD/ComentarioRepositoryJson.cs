using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using NetTicket.Data.Connection;

namespace NetTicket.Api.Data.JsonRepositoriesCRUD
{
    public class ComentarioRepositoryJson
    {
        private readonly Conexion _conexion;

        public ComentarioRepositoryJson(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<int> CreateComentarioRepositoryJson(int ticketId, int usuarioId, string texto, DateTime fecha)
        {
            try
            {
                await using MySqlConnection cn = _conexion.ObtenerConexion();
                await cn.OpenAsync();

                await using MySqlCommand cmd = new MySqlCommand("ComentarioRepository_CreateJson", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("TicketId", ticketId);
                cmd.Parameters.AddWithValue("UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("Texto", texto);
                cmd.Parameters.AddWithValue("Fecha", fecha);

                var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                return id;
            }catch(Exception ex)
            {
                Console.WriteLine("ComentarioRepositoryJson CreateComentarioRepositoryJson " + ex.Message);
                throw;
            }


        }


    }
}
