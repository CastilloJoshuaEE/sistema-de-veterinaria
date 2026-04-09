using CapaDatos.Interface;
using CapaDatos.SQL;
using System;
using System.Data;

namespace CapaNegocio
{
    public class CL_Instrumento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal CostoUso { get; set; }

        private IInstrumento obj_instrumento = new CL_InterfaceInstrumento();

        public DataTable ObtenerInstrumentosDisponibles()
        {
            return obj_instrumento.ObtenerInstrumentosDisponibles();
        }

        public CL_Instrumento ObtenerInstrumentoPorId(int idInstrumento)
        {
            return obj_instrumento.ObtenerInstrumentoPorId(idInstrumento);
        }
        public bool GuardarInstrumentoUsado(int idAtencionMedica, int idInstrumento)
        {
            return obj_instrumento.InsertarInstrumentoUsado(idAtencionMedica, idInstrumento);
        }
        public DataTable ObtenerInstrumentosPorAtencion(int idAtencionMedica)
        {
            return obj_instrumento.ObtenerInstrumentosPorAtencion(idAtencionMedica);
        }
    }
}