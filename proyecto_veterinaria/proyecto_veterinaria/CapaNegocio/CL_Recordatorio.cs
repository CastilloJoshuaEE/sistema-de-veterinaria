using CapaDatos.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CL_Recordatorio
    {
        public int Id { get; set; }
        public int? IdUsuario { get; set; }
        public int? IdCita { get; set; }
        public int? IdVacuna { get; set; }
        public string Tipo { get; set; }
        public string Mensaje { get; set; }
        public DateTime FechaEnvio { get; set; }
        public bool Leido { get; set; }
        public int ContadorMostrado { get; set; }

        private CL_InterfaceRecordatorio objRecordatorio = new CL_InterfaceRecordatorio();

        public List<CL_Recordatorio> ObtenerRecordatoriosPendientes(int idUsuario)
        {
            var result = new List<CL_Recordatorio>();
            var dt = objRecordatorio.ObtenerRecordatoriosPendientes(idUsuario);

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new CL_Recordatorio
                {
                    Id = Convert.ToInt32(row["ID_RECORDATORIO"]),
                    IdUsuario = row["ID_USUARIO"] != DBNull.Value ? Convert.ToInt32(row["ID_USUARIO"]) : (int?)null,
                    IdCita = row["ID_CITA"] != DBNull.Value ? Convert.ToInt32(row["ID_CITA"]) : (int?)null,
                    IdVacuna = row["ID_VACUNA"] != DBNull.Value ? Convert.ToInt32(row["ID_VACUNA"]) : (int?)null,
                    Tipo = row["TIPO"].ToString(),
                    Mensaje = row["MENSAJE"].ToString(),
                    FechaEnvio = Convert.ToDateTime(row["FECHA_ENVIO"]),
                    Leido = Convert.ToBoolean(row["LEIDO"])
                });
            }

            return result;
        }

        public bool MarcarComoLeido(int idRecordatorio)
        {
            try
            {
                return objRecordatorio.MarcarComoLeido(idRecordatorio);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al marcar recordatorio como leído: {ex.Message}");
            }
        }

        public void GenerarRecordatoriosPendientes(int idUsuario)
        {
            objRecordatorio.GenerarRecordatoriosPendientes(idUsuario);
        }

        public void IncrementarContador(int idRecordatorio)
        {
            objRecordatorio.IncrementarContador(idRecordatorio);
        }

        public int ObtenerContador(int idRecordatorio)
        {
            return objRecordatorio.ObtenerContador(idRecordatorio);
        }

        public DataTable ObtenerTodosRecordatorios(DateTime fechaInicio, DateTime fechaFin)
        {
            return objRecordatorio.ObtenerTodosRecordatorios(fechaInicio, fechaFin);
        }

        public int RegistrarRecordatorio(int? idUsuario, int? idCita, int? idVacuna, string tipo, string mensaje)
        {
            try
            {
                return objRecordatorio.RegistrarRecordatorio(idUsuario, idCita, idVacuna, tipo, mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar recordatorio: {ex.Message}");
            }
        }

        public bool ActualizarRecordatorio(int idRecordatorio, string mensaje, bool? leido = null)
        {
            try
            {
                return objRecordatorio.ActualizarRecordatorio(idRecordatorio, mensaje, leido);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar recordatorio: {ex.Message}");
            }
        }

        public bool EliminarRecordatorio(int idRecordatorio)
        {
            try
            {
                return objRecordatorio.EliminarRecordatorio(idRecordatorio);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar recordatorio: {ex.Message}");
            }
        }

        public DataTable ObtenerConfiguracionesRecordatorios()
        {
            try
            {
                return objRecordatorio.ObtenerConfiguracionesRecordatorios();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener configuraciones de recordatorios: {ex.Message}");
            }
        }

        public bool ActualizarConfiguracionRecordatorio(int idConfig, string mensaje, bool activo)
        {
            try
            {
                return objRecordatorio.ActualizarConfiguracionRecordatorio(idConfig, mensaje, activo);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar configuración de recordatorio: {ex.Message}");
            }
        }
        public DataTable ObtenerCorreosUsuarios()
        {
            try
            {
                return objRecordatorio.ObtenerCorreosUsuarios();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener correos de usuarios: {ex.Message}");
            }
        }

        public DataTable ObtenerCitasPendientes()
        {
            try
            {
                return objRecordatorio.ObtenerCitasPendientes();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener citas pendientes: {ex.Message}");
            }
        }

        public DataTable ObtenerVacunasProximas()
        {
            try
            {
                return objRecordatorio.ObtenerVacunasProximas();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener vacunas próximas: {ex.Message}");
            }
        }

        public int RegistrarRecordatorio(string correoUsuario, int? idCita, int? idVacuna, string tipo, string mensaje, string anticipacion)
        {
            try
            {
                return objRecordatorio.RegistrarRecordatorio(correoUsuario, idCita, idVacuna, tipo, mensaje, anticipacion);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar recordatorio: {ex.Message}");
            }
        }
        public DataTable ObtenerVacunasAplicadas(int idVacuna)
{
            return objRecordatorio.ObtenerVacunasAplicadas(idVacuna);
        }
    }
}