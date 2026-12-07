using MySqlConnector;
using NetTicket.Data.Connection;
using NetTicket.Api.Input.InputDTOs;
using NetTicket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NetTicket.Api.Data.JsonRepositoriesCRUD
{
    public class CategoriaRepositoryJson
    {
        private readonly Conexion _conexion;

        public CategoriaRepositoryJson(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<int> CreateCategoriaRepositoryJson(string nombre)
        {
            try
            {
                await using MySqlConnection cn = _conexion.ObtenerConexion();
                await cn.OpenAsync();

                await using MySqlCommand cmd = new MySqlCommand("CategoriaRepository_CreateJson", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Nombre", nombre);

                var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                return id;
            }
            catch(Exception ex)
            {
                Console.WriteLine("CategoriaRepositoryJson CreateCategoriaRepositoryJson " + ex.Message);
                throw;
            }
        }


    }
}
