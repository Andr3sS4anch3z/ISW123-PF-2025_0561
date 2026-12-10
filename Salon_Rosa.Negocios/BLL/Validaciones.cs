using System;
using System.Linq;


namespace Salon_Rosa.Negocios.BLL
{
    // Validaciones que se repiten en varias clases de negocios
    public class Validaciones
    {
        // Acepta el teléfono con o sin guiones o espacios y exige 10 dígitos.
        // Devuelve el teléfono ya con formato: 809-555-0101
        public static bool TelefonoValido(string telefono, out string formateado)
        {
            formateado = string.Empty;

            if (string.IsNullOrWhiteSpace(telefono))
            {
                return false;
            }

            if (telefono.Any(ch => !char.IsDigit(ch) && ch != '-' && ch != ' '))
            {
                return false;
            }

            string digitos = new string(telefono.Where(char.IsDigit).ToArray());
            if (digitos.Length != 10)
            {
                return false;
            }

            formateado = digitos.Substring(0, 3) + "-" + digitos.Substring(3, 3) + "-" + digitos.Substring(6);
            return true;
        }
    }
}
