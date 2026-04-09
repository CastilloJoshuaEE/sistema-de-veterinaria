using CapaDatos.SQL;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using static CapaNegocio.CL_Cita;

namespace CapaDatos.Interface
{
    public interface IInstrumento
    {
        DataTable ObtenerInstrumentosDisponibles();
        CL_Instrumento ObtenerInstrumentoPorId(int idInstrumento);
        DataTable ObtenerInstrumentosPorAtencion(int idAtencionMedica);
        bool InsertarInstrumentoUsado(int idAtencionMedica, int idInstrumento);
    }

    public class CL_InterfaceInstrumento : IInstrumento
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerInstrumentosDisponibles()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_INSTRUMENTOS_DISPONIBLES", new List<Parametros>());
        }

        public CL_Instrumento ObtenerInstrumentoPorId(int idInstrumento)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_INSTRUMENTO", SqlDbType.Int, idInstrumento));

            var dt = obj_db.ejecutaSP_Query("SP_OBTENER_INSTRUMENTO_POR_ID", lista_parameters);

            if (dt.Rows.Count > 0)
            {
                return new CL_Instrumento()
                {
                    Id = Convert.ToInt32(dt.Rows[0]["ID_INSTRUMENTO"]),
                    Nombre = dt.Rows[0]["NOMBRE"].ToString(),
                    Descripcion = dt.Rows[0]["DESCRIPCION"].ToString(),
                    CostoUso = Convert.ToDecimal(dt.Rows[0]["COSTO_USO"])
                };
            }

            return null;
        }
        public bool InsertarInstrumentoUsado(int idAtencionMedica, int idInstrumento)
        {
            List<Parametros> lista_parameters = new List<Parametros>
        {
            new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica),
            new Parametros("@ID_INSTRUMENTO", SqlDbType.Int, idInstrumento)
        };

            return obj_db.ejecutaSP_NonQuery("SP_INSERTAR_INSTRUMENTO_USADO", lista_parameters);
        }

        public DataTable ObtenerInstrumentosPorAtencion(int idAtencionMedica)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_INSTRUMENTOS_POR_ATENCION", lista_parameters);
        }

    }
}
