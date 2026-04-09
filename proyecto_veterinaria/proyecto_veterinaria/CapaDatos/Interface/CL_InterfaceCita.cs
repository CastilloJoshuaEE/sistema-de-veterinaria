using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface ICita
    {
        DataTable ObtenerCitasPorFecha(DateTime fecha);
        DataTable ObtenerCitasPorCliente(int idCliente);
        DataTable ObtenerCitaPorId(int idCita);
        int AgendarCita(int idCliente, int idServicio, DateTime fechaHora, string observaciones = null, string idsMascotas = null);
        bool ActualizarCitaCompleta(int idCita, int idCliente, int idServicio, DateTime fechaHora, string estado, string observaciones, string idsMascotas = null);
        bool ActualizarObservacionesCita(int idCita, string observaciones);
        bool CancelarCita(int idCita, string motivo);
        DataTable ObtenerCitasPendientes();
        DataTable ObtenerCitasProximas(int dias = 7);
        DataTable ObtenerMascotasAsignadas(int idCita);
        DataTable ObtenerMascotasNoAsignadas(int idCita, int idCliente);
        bool AsignarMascotas(int idCita, string idsMascotas);
        bool QuitarMascota(int idAsignacion);
        DataTable ObtenerTodasLasCitas();
        DataTable ObtenerCitasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        DataTable ObtenerCitaCompleta(int idCita);
        DataTable ObtenerCitasPorServicioYVeterinario(int idServicio, int idVeterinario, string estado);
        bool VerificarMascotasPendientes(int idCita);
        bool MascotaTieneAtencionCompleta(int idCita, int idMascota);
        DataTable ObtenerMascotasPendientesPorCita(int idCita);

    }


    public class CL_InterfaceCita : ICita
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerCitasPorFecha(DateTime fecha)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@FECHA", SqlDbType.Date, fecha.Date)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_POR_FECHA", lista_parameters);
        }

        public DataTable ObtenerCitasPorCliente(int idCliente)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_POR_CLIENTE", lista_parameters);
        }

        public DataTable ObtenerCitasPorMascota(int idMascota)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_POR_MASCOTA", lista_parameters);
        }

        public DataTable ObtenerCitaPorId(int idCita)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITA_POR_ID", lista_parameters);
        }


        public int AgendarCita(int idCliente, int idServicio, DateTime fechaHora, string observaciones = null, string idsMascotas = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente),
                new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio),
                new Parametros("@FECHA_HORA", SqlDbType.DateTime, fechaHora),
                new Parametros("@OBSERVACIONES", SqlDbType.VarChar, observaciones ?? (object)DBNull.Value),
                new Parametros("@IDS_MASCOTAS", SqlDbType.VarChar, idsMascotas ?? (object)DBNull.Value)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_AGENDAR_CITA", lista_parameters);
            return resultado.Rows.Count > 0 ? Convert.ToInt32(resultado.Rows[0]["ID_CITA"]) : -1;
        }

        public bool ActualizarCitaCompleta(int idCita, int idCliente, int idServicio, DateTime fechaHora, string estado, string observaciones, string idsMascotas = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita),
                new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente),
                new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio),
                new Parametros("@FECHA_HORA", SqlDbType.DateTime, fechaHora),
                new Parametros("@ESTADO", SqlDbType.VarChar, estado),
                new Parametros("@OBSERVACIONES", SqlDbType.VarChar, observaciones ?? (object)DBNull.Value),
                new Parametros("@IDS_MASCOTAS", SqlDbType.VarChar, idsMascotas ?? (object)DBNull.Value)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_CITA_COMPLETA", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["RESULTADO"]) > 0;
        }
        public bool EliminarCitaCompleta(int idCita)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita)
            };

            var resultado = obj_db.ejecutaSP_NonQuery("SP_ELIMINAR_CITA_COMPLETA", lista_parameters);
            return resultado;
        }
        public bool ActualizarEstadoCita(int idCita, string estado)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita),
                new Parametros("@ESTADO", SqlDbType.VarChar, estado)
            };

            var resultado = obj_db.ejecutaSP_NonQuery("SP_ACTUALIZAR_ESTADO_CITA", lista_parameters);
            return resultado;
        }

        public bool ActualizarObservacionesCita(int idCita, string observaciones)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita),
                new Parametros("@OBSERVACIONES", SqlDbType.VarChar, observaciones ?? (object)DBNull.Value)
            };

            var resultado = obj_db.ejecutaSP_NonQuery("SP_ACTUALIZAR_OBSERVACIONES_CITA", lista_parameters);
            return resultado;
        }

        public bool CancelarCita(int idCita, string motivo)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita),
                new Parametros("@MOTIVO", SqlDbType.VarChar, motivo ?? (object)DBNull.Value)
            };

            var resultado = obj_db.ejecutaSP_NonQuery("SP_CANCELAR_CITA", lista_parameters);
            return resultado;
        }

        public DataTable ObtenerCitasPendientes()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_PENDIENTES", new List<Parametros>());
        }

        public DataTable ObtenerCitasProximas(int dias = 7)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@DIAS", SqlDbType.Int, dias)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_PROXIMAS", lista_parameters);
        }
       
        public DataTable ObtenerTodasLasCitas()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_TODAS_LAS_CITAS", new List<Parametros>());
        }
        public DataTable ObtenerCitasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            List<Parametros> lista_parameters = new List<Parametros>
        {
            new Parametros("@FECHA_INICIO", SqlDbType.Date, fechaInicio),
            new Parametros("@FECHA_FIN", SqlDbType.Date, fechaFin)
        };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_POR_RANGO_FECHAS", lista_parameters);
        }
        public DataTable ObtenerMascotasAsignadas(int idCita)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CITA", SqlDbType.Int, idCita));
            return obj_db.ejecutaSP_Query("SP_OBTENER_MASCOTAS_POR_CITA", lista_parameters);
        }

        public DataTable ObtenerMascotasNoAsignadas(int idCita, int idCliente)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CITA", SqlDbType.Int, idCita));
            lista_parameters.Add(new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente));
            return obj_db.ejecutaSP_Query("SP_OBTENER_MASCOTAS_NO_ASIGNADAS_CITA", lista_parameters);
        }

        public bool AsignarMascotas(int idCita, string idsMascotas)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CITA", SqlDbType.Int, idCita));
            lista_parameters.Add(new Parametros("@IDS_MASCOTAS", SqlDbType.VarChar, idsMascotas));

            var resultado = obj_db.ejecutaSP_Query("SP_ASIGNAR_MASCOTAS_A_CITA", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ASIGNACIONES_REALIZADAS"]) > 0;
        }

        public bool QuitarMascota(int idAsignacion)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_MASCOTA_CITA", SqlDbType.Int, idAsignacion));

            var resultado = obj_db.ejecutaSP_Query("SP_QUITAR_MASCOTA_DE_CITA", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }

        public DataTable ObtenerCitaCompleta(int idCita)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CITA", SqlDbType.Int, idCita));
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITA_COMPLETA", lista_parameters);
        }
        public DataTable ObtenerCitasPorServicioYVeterinario(int idServicio, int idVeterinario, string estado)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio),
                new Parametros("@ID_VETERINARIO", SqlDbType.Int, idVeterinario),
                new Parametros("@ESTADO", SqlDbType.VarChar, estado)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_CITAS_POR_SERVICIO_VETERINARIO", lista_parameters);
        }
        public bool VerificarMascotasPendientes(int idCita)
        {
            List<Parametros> parametros = new List<Parametros>
    {
        new Parametros("@ID_CITA", SqlDbType.Int, idCita)
    };

            var resultado = obj_db.ejecutaSP_Query("SP_VERIFICAR_MASCOTAS_PENDIENTES", parametros);

            // Si el procedimiento devuelve filas, hay mascotas pendientes
            return resultado.Rows.Count > 0;
        }
        public DataTable ObtenerMascotasPendientesPorCita(int idCita)
        {
            List<Parametros> parametros = new List<Parametros>
        {
            new Parametros("@ID_CITA", SqlDbType.Int, idCita)
        };
            return obj_db.ejecutaSP_Query("SP_OBTENER_MASCOTAS_PENDIENTES_POR_CITA", parametros);
        }

        public bool MascotaTieneAtencionCompleta(int idCita, int idMascota)
        {
            List<Parametros> parametros = new List<Parametros>
        {
            new Parametros("@ID_CITA", SqlDbType.Int, idCita),
            new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
        };

            var resultado = obj_db.ejecutaSP_Query("SP_VERIFICAR_ATENCION_MASCOTA", parametros);
            return resultado.Rows.Count > 0 && Convert.ToBoolean(resultado.Rows[0]["ATENDIDA"]);
        }

    }
}