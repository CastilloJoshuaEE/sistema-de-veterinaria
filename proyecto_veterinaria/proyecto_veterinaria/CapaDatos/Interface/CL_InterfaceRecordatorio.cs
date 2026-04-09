using CapaDatos.SQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos.Interface
{
    public interface IRecordatorio
    {
        DataTable ObtenerRecordatoriosPendientes(int idUsuario);
        bool MarcarComoLeido(int idRecordatorio);
        void GenerarRecordatoriosPendientes(int idUsuario);
        DataTable ObtenerTodosRecordatorios(DateTime fechaInicio, DateTime fechaFin);
        void IncrementarContador(int idRecordatorio);
        int ObtenerContador(int idRecordatorio);

        DataTable ObtenerCorreosUsuarios();
        DataTable ObtenerCitasPendientes();
        DataTable ObtenerVacunasProximas();
        int RegistrarRecordatorio(string correoUsuario, int? idCita, int? idVacuna, string tipo, string mensaje, string anticipacion);
        bool ActualizarRecordatorio(int idRecordatorio, string mensaje, bool? leido);
        bool EliminarRecordatorio(int idRecordatorio);
        DataTable ObtenerConfiguracionesRecordatorios();
        bool ActualizarConfiguracionRecordatorio(int idConfig, string mensaje, bool activo);
        DataTable ObtenerVacunasAplicadas(int idVacuna);
    }
    public class CL_InterfaceRecordatorio : IRecordatorio
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerRecordatoriosPendientes(int idUsuario)
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@ID_USUARIO", SqlDbType.Int, idUsuario)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_RECORDATORIOS_PENDIENTES", lista_parametros);
        }

        public bool MarcarComoLeido(int idRecordatorio)
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@ID_RECORDATORIO", SqlDbType.Int, idRecordatorio)
            };

            DataTable dtResultado = obj_db.ejecutaSP_Query("SP_MARCAR_RECORDATORIO_LEIDO", lista_parametros);

            if (dtResultado.Rows.Count > 0)
            {
                return Convert.ToInt32(dtResultado.Rows[0]["RESULTADO"]) == 1;
            }

            return false;
        }

        public void GenerarRecordatoriosPendientes(int idUsuario)
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@ID_USUARIO", SqlDbType.Int, idUsuario)
            };
            obj_db.ejecutaSP_NonQuery("SP_VERIFICAR_RECORDATORIOS", lista_parametros);
        }

        public void IncrementarContador(int idRecordatorio)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_RECORDATORIO", SqlDbType.Int, idRecordatorio)
            };
            obj_db.ejecutaSP_NonQuery("SP_INCREMENTAR_CONTADOR_RECORDATORIO", parametros);
        }

        public int ObtenerContador(int idRecordatorio)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_RECORDATORIO", SqlDbType.Int, idRecordatorio)
            };

            DataTable dt = obj_db.ejecutaSP_Query("SP_OBTENER_CONTADOR_RECORDATORIO", parametros);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["CONTADOR_MOSTRADO"]);
            }

            return 0;
        }

        public DataTable ObtenerTodosRecordatorios(DateTime fechaInicio, DateTime fechaFin)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@FECHA_INICIO", SqlDbType.DateTime, fechaInicio),
                new Parametros("@FECHA_FIN", SqlDbType.DateTime, fechaFin)
            };

            return obj_db.ejecutaSP_Query("SP_OBTENER_TODOS_RECORDATORIOS", parametros);
        }

        public int RegistrarRecordatorio(int? idUsuario, int? idCita, int? idVacuna, string tipo, string mensaje)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_USUARIO", SqlDbType.Int, idUsuario ?? (object)DBNull.Value),
                new Parametros("@ID_CITA", SqlDbType.Int, idCita ?? (object)DBNull.Value),
                new Parametros("@ID_VACUNA", SqlDbType.Int, idVacuna ?? (object)DBNull.Value),
                new Parametros("@TIPO", SqlDbType.VarChar, tipo),
                new Parametros("@MENSAJE", SqlDbType.VarChar, mensaje)
            };

            DataTable dt = obj_db.ejecutaSP_Query("SP_REGISTRAR_RECORDATORIO", parametros);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["ID_RECORDATORIO"]);
            }

            return -1;
        }

        public bool ActualizarRecordatorio(int idRecordatorio, string mensaje, bool? leido)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_RECORDATORIO", SqlDbType.Int, idRecordatorio),
                new Parametros("@MENSAJE", SqlDbType.VarChar, mensaje),
                new Parametros("@LEIDO", SqlDbType.Bit, leido ?? (object)DBNull.Value)
            };

            DataTable dt = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_RECORDATORIO", parametros);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["FILAS_AFECTADAS"]) > 0;
            }

            return false;
        }

        public bool EliminarRecordatorio(int idRecordatorio)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_RECORDATORIO", SqlDbType.Int, idRecordatorio)
            };

            DataTable dt = obj_db.ejecutaSP_Query("SP_ELIMINAR_RECORDATORIO", parametros);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["FILAS_AFECTADAS"]) > 0;
            }

            return false;
        }

        public DataTable ObtenerConfiguracionesRecordatorios()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_CONFIG_RECORDATORIOS", new List<Parametros>());
        }

        public bool ActualizarConfiguracionRecordatorio(int idConfig, string mensaje, bool activo)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_CONFIG", SqlDbType.Int, idConfig),
                new Parametros("@MENSAJE", SqlDbType.VarChar, mensaje),
                new Parametros("@ACTIVO", SqlDbType.Bit, activo)
            };

            DataTable dt = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_CONFIG_RECORDATORIO", parametros);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["FILAS_AFECTADAS"]) > 0;
            }

            return false;
        }
        public DataTable ObtenerCorreosUsuarios()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_CORREOS_USUARIOS", new List<Parametros>());
        }

        public DataTable ObtenerCitasPendientes()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_PENDIENTES", new List<Parametros>());
        }

        public DataTable ObtenerVacunasProximas()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_VACUNAS_PROXIMAS", new List<Parametros>());
        }

        public int RegistrarRecordatorio(string correoUsuario, int? idCita, int? idVacuna, string tipo, string mensaje, string anticipacion)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@CORREO_USUARIO", SqlDbType.VarChar, correoUsuario ?? (object)DBNull.Value),
                new Parametros("@ID_CITA", SqlDbType.Int, idCita ?? (object)DBNull.Value),
                new Parametros("@ID_VACUNA", SqlDbType.Int, idVacuna ?? (object)DBNull.Value),
                new Parametros("@TIPO", SqlDbType.VarChar, tipo),
                new Parametros("@MENSAJE", SqlDbType.VarChar, mensaje),
                new Parametros("@ANTICIPACION", SqlDbType.VarChar, anticipacion ?? (object)DBNull.Value)
            };

            DataTable dt = obj_db.ejecutaSP_Query("SP_REGISTRAR_RECORDATORIO", parametros);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["ID_RECORDATORIO"]);
            }

            return -1;
        }
        public DataTable ObtenerVacunasAplicadas(int idVacuna)
        {
            try
            {
                List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_VACUNA", SqlDbType.Int, idVacuna)
            };

                return obj_db.ejecutaSP_Query("SP_OBTENER_DETALLES_VACUNA", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener detalles de vacuna: {ex.Message}");
            }
        }
    }
}