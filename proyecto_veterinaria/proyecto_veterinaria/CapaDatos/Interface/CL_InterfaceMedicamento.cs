using CapaDatos.SQL;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos.Interface
{
    public interface IMedicamento
    {
        bool InsertarMedicamentoRecetado(int idAtencionMedica, int idMedicamento,
                                       string dosis, string frecuencia, string duracion);
        DataTable ObtenerMedicamentosDisponibles();
        CL_Medicamento ObtenerMedicamentoPorId(int idMedicamento);
        DataTable ObtenerMedicamentosPorAtencion(int idAtencionMedica);
    }
    public class CL_InterfaceMedicamento : IMedicamento
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerMedicamentosDisponibles()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_MEDICAMENTOS_DISPONIBLES", new List<Parametros>());
        }

        public CL_Medicamento ObtenerMedicamentoPorId(int idMedicamento)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_MEDICAMENTO", SqlDbType.Int, idMedicamento));

            var dt = obj_db.ejecutaSP_Query("SP_OBTENER_MEDICAMENTO_POR_ID", lista_parameters);

            if (dt.Rows.Count > 0)
            {
                return new CL_Medicamento()
                {
                    Id = Convert.ToInt32(dt.Rows[0]["ID_MEDICAMENTO"]),
                    Nombre = dt.Rows[0]["NOMBRE"].ToString(),
                    Descripcion = dt.Rows[0]["DESCRIPCION"].ToString(),
                    Precio = Convert.ToDecimal(dt.Rows[0]["PRECIO"])
                };
            }

            return null;
        }

        private int? ObtenerUltimoInstrumentoUsado(int idAtencionMedica)
        {
            try
            {
                List<Parametros> parametros = new List<Parametros>();
                parametros.Add(new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica));

                var resultado = obj_db.ejecutaSP_Query("SP_OBTENER_ULTIMO_INSTRUMENTO_USADO", parametros);

                if (resultado.Rows.Count > 0)
                {
                    return Convert.ToInt32(resultado.Rows[0]["ID_INSTRUMENTO_USADO"]);
                }
                return null;
            }
            catch
            {
                return null;
            }
        }
        public bool InsertarMedicamentoRecetado(int idAtencionMedica, int idMedicamento,
                                           string dosis, string frecuencia, string duracion)
        {
            List<Parametros> lista_parameters = new List<Parametros>
        {
            new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica),
            new Parametros("@ID_MEDICAMENTO", SqlDbType.Int, idMedicamento),
            new Parametros("@DOSIS", SqlDbType.VarChar, dosis ?? (object)DBNull.Value),
            new Parametros("@FRECUENCIA", SqlDbType.VarChar, frecuencia ?? (object)DBNull.Value),
            new Parametros("@DURACION", SqlDbType.VarChar, duracion ?? (object)DBNull.Value)
        };

            return obj_db.ejecutaSP_NonQuery("SP_INSERTAR_MEDICAMENTO_RECETADO", lista_parameters);
        }
        public DataTable ObtenerMedicamentosPorAtencion(int idAtencionMedica)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_MEDICAMENTOS_POR_ATENCION", parametros);
        }
    }
}