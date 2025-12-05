using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace humedad
{
    public class RangoHumedad
    {
        public decimal minimo;
        public decimal maximo;

        public RangoHumedad(decimal minimo, decimal maximo)
        {
            this.minimo = minimo;
            this.maximo = maximo;
        }
    }

    public class SendData
    {
        public decimal tiempo;
        public bool activacionForzada;
        public bool desactivacionForzada;
        public RangoHumedad? rangoHumedad;

        public SendData(decimal tiempo, bool activacionForzada, bool desactivacionForzada, RangoHumedad? rangoHumedad)
        {
            this.tiempo = tiempo;
            this.activacionForzada = activacionForzada;
            this.desactivacionForzada = desactivacionForzada;
            this.rangoHumedad = rangoHumedad;
        }
    }
}
