using NetTicket.Data.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetTicket.Api.Data.JsonRepositoriesCRUD
{
    public class ComentarioRepositoryJson
    {
        private readonly Conexion _conexion;

        public ComentarioRepositoryJson(Conexion conexion)
        {
            _conexion = conexion;
        }


    }
}
