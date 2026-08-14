using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _012IP_BE;
using _012IP_DAL;

namespace _012IP_BLL
{
    public class PacienteBLL
    {
        public PacienteBLL()
        {
            pacientedal = new PacienteDAL();
        }
        PacienteDAL pacientedal;

        public void RegistrarPaciente(PacienteBE nuevoPaciente)
        {
            try
            {
                if (pacientedal.ObtenerPorDNI(nuevoPaciente.DNI) == null)
                {
                    pacientedal.RegistrarPaciente(nuevoPaciente);
                }
                else { throw new Exception("Paciente existente"); }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public PacienteBE IdentificarDNI(string dni)
        {
            return pacientedal.ObtenerPorDNI(dni);
        }
        public List<PacienteBE> ListarPaciente() => pacientedal.ListarPaciente();

        public List<PacienteBE> Buscar(string txt)
        {
            return pacientedal.ListarPaciente().Where(x => x.DNI.StartsWith(txt, StringComparison.Ordinal) || x.Nombre.StartsWith(txt, StringComparison.Ordinal)).ToList();
        }
    }

    }
