using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace humedad
{
    internal class ReceiveDataSave
    {
        public ObjectId id { get; set; }
        public DateTime fechaHora { get; set; }
        required public ReceiveData datosSensor { get; set; }
    }
}
