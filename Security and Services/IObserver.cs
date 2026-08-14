using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security_and_Services
{
    public interface IObserver
    {
        void Actualizar(LanguageManager lenguaje);
    }
}
