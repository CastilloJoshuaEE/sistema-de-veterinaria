using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IHistorial
    {
        DataTable ObtenerHistorialPorMascota(int idMascota);
        bool RegistrarHistorialMedico(int idMascota, int? idCita, int? idAtencionMedica);
        DataTable ObtenerHistorialCompletoPorMascota(int idMascota);
        DataTable ObtenerVacunasPorMascota(int idMascota);
    }

    public class CL_InterfaceHistorial : IHistorial
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerHistorialPorMascota(int idMascota)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_HISTORIAL_MEDICO_POR_MASCOTA", lista_parameters);
        }

        public bool RegistrarHistorialMedico(int idMascota, int? idCita, int? idAtencionMedica)
        {
            try
            {
                List<Parametros> parametros = new List<Parametros>
                {
                    new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
                    new Parametros("@ID_CITA", SqlDbType.Int, idCita ?? (object)DBNull.Value),
                    new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica ?? (object)DBNull.Value)
                };

                var resultado = obj_db.ejecutaSP_Query("SP_REGISTRAR_HISTORIAL", parametros);
                return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ID_HISTORIAL"]) > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar en el historial médico: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
       

        public DataTable ObtenerHistorialCompletoPorMascota(int idMascota)
        {
            List<Parametros> parametros = new List<Parametros>
    {
        new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
    };
            return obj_db.ejecutaSP_Query("SP_OBTENER_HISTORIAL_COMPLETO_POR_MASCOTA", parametros);
        }
        public DataTable ObtenerVacunasPorMascota(int idMascota)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_VACUNAS_APLICADAS_POR_MASCOTA", parametros);
        }

    }
}
