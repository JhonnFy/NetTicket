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
    public class DeserializarEstadosJson
    {

        private readonly RutaJsonRepository _rutaJsonRepository;

        public DeserializarEstadosJson(RutaJsonRepository rutaJsonRepository)
        {
            _rutaJsonRepository = rutaJsonRepository;
        }

        public async Task<List<EstadosInput>> DeserializarEstados()
        {
            try
            {
                string ruta = await _rutaJsonRepository.ConsultarRutasJson("EstadosApi");
                using FileStream stream = File.OpenRead(ruta);

                var inputEstados = await JsonSerializer.DeserializeAsync<List<EstadosInput>>(stream);

                return inputEstados ?? new List<EstadosInput>();

            }catch(Exception ex)
            {
                Console.WriteLine("DeserializarEstadosJson DeserializarEstados " + ex.Message);
                throw;
            }

        }
    }
}
