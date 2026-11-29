using NetTicket.Api.Output.OutputDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using NetTicket.Api.Input.InputDTOs;
using NetTicket.Api.Input.JsonRepositoriesCRUD;

namespace NetTicket.Api.Input.Deserializar
{
    public class DeserializarUsuariosJson
    {

        private readonly RutaJsonRepository _rutaJsonRepository;

        public DeserializarUsuariosJson(RutaJsonRepository rutaJsonRepository)
        {
            _rutaJsonRepository = rutaJsonRepository;
        }

        public async Task<List<UsuariosInput>> DeserializarUsuarios()
        {
            try
            {
                string ruta = await _rutaJsonRepository.ConsultarRutasJson("UsuariosApi");
                using FileStream stream = File.OpenRead(ruta);

                var inputUsuarios = await JsonSerializer.DeserializeAsync<List<UsuariosInput>>(stream);

                return inputUsuarios ?? new List<UsuariosInput>();

            }
            catch(Exception ex)
            {
                Console.WriteLine("DeserializarUsuariosJson DeserializarUsuarios " + ex.Message);
                throw;
            }
        }
    }
}
