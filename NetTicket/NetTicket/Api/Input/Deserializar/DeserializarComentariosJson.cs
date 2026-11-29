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
    public class DeserializarComentariosJson
    {

        private readonly RutaJsonRepository _rutaJsonRepository;

        public DeserializarComentariosJson(RutaJsonRepository rutaJsonRepository)
        {
            _rutaJsonRepository = rutaJsonRepository;
        }

        public async Task<List<ComentariosInput>> DeserializarComentarios()
        {
            try
            {
                string ruta = await _rutaJsonRepository.ConsultarRutasJson("ComentariosApi");
                using FileStream stream = File.OpenRead(ruta);

                var inputComentarios = await JsonSerializer.DeserializeAsync<List<ComentariosInput>>(stream);

                return inputComentarios ?? new List<ComentariosInput>();

            }
            catch (Exception ex)
            {
                Console.WriteLine("DeserializarComentariosJson DeserializarComentarios " + ex.Message);
                throw;
            }
        }
    }
}
