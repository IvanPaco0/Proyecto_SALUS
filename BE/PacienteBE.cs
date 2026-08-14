using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public class PacienteBE
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; }
        public string Email { get; set; }
        public decimal Telefono { get; set; }

        public PacienteBE(string nombre, string apellido, string dNI, DateTime fechaNacimiento, string genero,string email, decimal telefono)
        {
            Nombre = nombre;
            Apellido = apellido;
            DNI = dNI;
            FechaNacimiento = fechaNacimiento;
            Genero = genero;
            Email = email;
            Telefono = telefono;
        }   
    }
}
