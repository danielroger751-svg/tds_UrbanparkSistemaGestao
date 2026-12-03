using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Model
{
    public class Permanencia
    {

        private int _diasPermanencia;
        private int _horasTotalPermanencia;
        private int _minutosPermanencia;
        private int _minutoPermanencia;


        public int DiasPermanencia { get => _diasPermanencia; set => _diasPermanencia = value; }
        public int HorasTotalPermanencia { get => _horasTotalPermanencia; set => _horasTotalPermanencia = value; }
        public int MinutosPermanencia { get => _minutosPermanencia; set => _minutosPermanencia = value; }
        public int MinutoPermanencia { get => _minutoPermanencia; set => _minutoPermanencia = value; }


        public Permanencia(int diasPermanencia, int horasTotalPermanencia, int minutosPermanencia, int minutoPermanencia)
        {
            DiasPermanencia = diasPermanencia;
            HorasTotalPermanencia = horasTotalPermanencia;
            MinutosPermanencia = minutosPermanencia;
            MinutoPermanencia = minutoPermanencia;
        }

    }
}
