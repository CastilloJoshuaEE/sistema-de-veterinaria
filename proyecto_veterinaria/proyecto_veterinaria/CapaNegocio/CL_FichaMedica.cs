using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_FichaMedica
    {
        private IFichaMedica objFichaMedica = new CL_InterfaceFichaMedica();

        public DataTable ObtenerFichaMedica(int idMascota)
        {
            return objFichaMedica.ObtenerFichaMedica(idMascota);
        }

        public bool ActualizarFichaMedica(int idMascota, string alergias, string enfermedadesCronicas, string observaciones)
        {
            return objFichaMedica.ActualizarFichaMedica(idMascota, alergias, enfermedadesCronicas, observaciones);
        }
    }
}