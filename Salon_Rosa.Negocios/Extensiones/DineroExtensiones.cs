using System;
using System.Globalization;

namespace Salon_Rosa.Negocios
{
    public static class DineroExtensiones
    {
        private static readonly CultureInfo CulturaRD = new CultureInfo("es-DO");

        // Método de extensión: se usa como  precio.ComoMoneda()  ->  RD$1,500.00
        public static string ComoMoneda(this decimal monto)
        {
            return monto.ToString("C2", CulturaRD);
        }
    }
}
