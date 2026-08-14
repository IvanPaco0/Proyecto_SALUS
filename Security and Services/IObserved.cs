using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security_and_Services
{
     interface IObserved
    {
        void NotificarObservadores();
        void AgregarObservador(IObserver observable);
        void EliminarObservador(IObserver observable);

    }
}
