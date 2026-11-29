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
    public class DeserializarCategoriasJson
    {
        private readonly RutaJsonRepository _rutaJsonRepository;

        public DeserializarCategoriasJson(RutaJsonRepository rutaJsonRepository)
        {
            _rutaJsonRepository = rutaJsonRepository;
        }


        public async Task<List<CategoriaInput>> DeserializarCategorias()
        {
            try
            {
                string ruta = await _rutaJsonRepository.ConsultarRutasJson("CategoriasApi");
                using FileStream stream = File.OpenRead(ruta);

                var inputCategorias = await JsonSerializer.DeserializeAsync<List<CategoriaInput>>(stream);

                return inputCategorias ?? new List<CategoriaInput>();

            }
            catch(Exception ex)
            {
                Console.WriteLine("DeserializarCategoriasJson DeserializarCategorias " + ex.Message);
                throw;
            }
        }
    }
}
