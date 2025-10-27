using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace CodigoDePrueba
{
    public class ReglaDeDescuento
    {
        private static double porcentaje1 = 0.03d;
        private static double porcentaje2 = 0.05d;
        private static double porcentaje3 = 0.10d;

        public static double calcular(Venta venta)
        {
            double total = venta.getTotal();
            if (total <= 0) throw new Exception("Valor Incorrecto");
            if (total <= 10000) return 0;
            if(total > 10000 && total<= 25000) return total * porcentaje1;
            if(total > 250000 && total <= 100000) return total * porcentaje2;
            return total * porcentaje3;
        }
    }
}
