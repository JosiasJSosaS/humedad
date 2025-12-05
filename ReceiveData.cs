using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace humedad
{
    internal class ReceiveData
    {
        public decimal humedadSuelo;
        public decimal humedadAmbiente;
        public decimal sensacionTermica;
        public decimal temperatura;

        public ReceiveData(decimal humedadSuelo, decimal humedadAmbiente, decimal sensacionTermica, decimal temperatura)
        {
            this.humedadSuelo = humedadSuelo;
            this.humedadAmbiente = humedadAmbiente;
            this.sensacionTermica = sensacionTermica;
            this.temperatura = temperatura;
        }
    }
}
