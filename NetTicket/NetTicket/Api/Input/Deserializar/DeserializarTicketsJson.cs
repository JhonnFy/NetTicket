using NetTicket.Api.Input.InputDTOs;
using NetTicket.Api.Input.JsonRepositoriesCRUD;
using NetTicket.Api.Output.OutputDTOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NetTicket.Api.Input.Deserializar
{
    public class DeserializarTicketsJson
    {

        private readonly RutaJsonRepository _rutaJsonRepository;

        public DeserializarTicketsJson(RutaJsonRepository rutaJsonRepository)
        {
            _rutaJsonRepository = rutaJsonRepository;
        }

        public async Task<List<TicketsInput>> DeserializarTickets()
        {
            try
            {
                string ruta = await _rutaJsonRepository.ConsultarRutasJson("TicketsApi");
                using FileStream stream = File.OpenRead(ruta);

                var inputTickets = await JsonSerializer.DeserializeAsync<List<TicketsInput>>(stream);

                return inputTickets ?? new List<TicketsInput>(); 
            }
            catch(Exception ex)
            {
                Console.WriteLine("DeserializarTicketsJson DeserializarTickets " + ex.Message);
                throw;
            }
        }
    }
}
