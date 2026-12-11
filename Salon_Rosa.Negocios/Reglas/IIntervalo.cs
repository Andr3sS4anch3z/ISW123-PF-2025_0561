using System;

namespace Salon_Rosa.Negocios
{
    public interface IIntervalo
    {
        DateTime Inicio { get; }
        DateTime Fin { get; }

        // true si este tramo y el otro se cruzan
        bool SeCruzaCon(IIntervalo otro);
    }
}
