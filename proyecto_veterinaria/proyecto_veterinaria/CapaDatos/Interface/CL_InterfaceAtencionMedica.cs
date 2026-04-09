using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IAtencionMedica
    {
        int InsertarAtencionMedica(int idCita, int idMascota, int idVeterinario, DateTime fecha,
                              string diagnostico, string tratamiento, string observaciones);
        DataTable ObtenerTodasAtencionesMedicas();
        DataTable ObtenerDetallesAtencionMedica(int idAtencionMedica);
        bool EliminarAtencionMedica(int idAtencionMedica);
        DataTable ObtenerAtencionesPorMascotaYCita(int idMascota, int idCita);
        DataTable ObtenerVacunasDisponibles();
        DataTable VerificarVacunaAplicada(int idMascota, string nombreVacuna);
        int RegistrarVacunaAplicada(int idMascota, string nombre, string descripcion,
                                   int periodoMeses, DateTime fechaAplicacion);
        bool ActualizarVacunaAplicada(int idVacuna, string nombre, string descripcion,
                                    int periodoMeses, DateTime fechaAplicacion, DateTime fechaProxima);
    }

    public class CL_InterfaceAtencionMedica : IAtencionMedica
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public int InsertarAtencionMedica(int idCita, int idMascota, int idVeterinario, DateTime fecha,
                                      string diagnostico, string tratamiento, string observaciones)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CITA", SqlDbType.Int, idCita),
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
                new Parametros("@ID_VETERINARIO", SqlDbType.Int, idVeterinario),
                new Parametros("@FECHA", SqlDbType.DateTime, fecha),
                new Parametros("@DIAGNOSTICO", SqlDbType.Text, diagnostico ?? (object)DBNull.Value),
                new Parametros("@TRATAMIENTO", SqlDbType.Text, tratamiento ?? (object)DBNull.Value),
                new Parametros("@OBSERVACIONES", SqlDbType.Text, observaciones ?? (object)DBNull.Value)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_INSERTAR_ATENCION_MEDICA", lista_parameters);
            return resultado.Rows.Count > 0 ? Convert.ToInt32(resultado.Rows[0]["ID_ATENCION_MEDICA"]) : -1;
        }

        public DataTable ObtenerTodasAtencionesMedicas()
        {
            List<Parametros> parametros = new List<Parametros>();
            return obj_db.ejecutaSP_Query("SP_OBTENER_TODAS_ATENCIONES_MEDICAS", parametros);
        }

        public DataTable ObtenerDetallesAtencionMedica(int idAtencionMedica)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_DETALLES_ATENCION_MEDICA", parametros);
        }

        public bool EliminarAtencionMedica(int idAtencionMedica)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica)
            };
            var resultado = obj_db.ejecutaSP_NonQuery("SP_ELIMINAR_ATENCION_MEDICA", parametros);
            return resultado;
        }

        public DataTable ObtenerAtencionesPorMascotaYCita(int idMascota, int idCita)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
                new Parametros("@ID_CITA", SqlDbType.Int, idCita)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_ATENCIONES_POR_MASCOTA_CITA", parametros);
        }
        public DataTable ObtenerVacunasDisponibles()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_VACUNAS_DISPONIBLES", new List<Parametros>());
        }

        public DataTable VerificarVacunaAplicada(int idMascota, string nombreVacuna)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
                new Parametros("@NOMBRE_VACUNA", SqlDbType.VarChar, nombreVacuna)
            };
            return obj_db.ejecutaSP_Query("SP_VERIFICAR_VACUNA_APLICADA_POR_MASCOTA", parametros);
        }

        public int RegistrarVacunaAplicada(int idMascota, string nombre, string descripcion,
                                         int periodoMeses, DateTime fechaAplicacion)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
                new Parametros("@NOMBRE", SqlDbType.VarChar, nombre),
                new Parametros("@DESCRIPCION", SqlDbType.VarChar, descripcion),
                new Parametros("@PERIODO_MESES", SqlDbType.Int, periodoMeses),
                new Parametros("@FECHA_APLICACION", SqlDbType.Date, fechaAplicacion)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_REGISTRAR_VACUNA_APLICADA", parametros);
            return resultado.Rows.Count > 0 ? Convert.ToInt32(resultado.Rows[0]["ID_VACUNA"]) : -1;
        }

        public bool ActualizarVacunaAplicada(int idVacuna, string nombre, string descripcion,
                                          int periodoMeses, DateTime fechaAplicacion, DateTime fechaProxima)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_VACUNA", SqlDbType.Int, idVacuna),
                new Parametros("@NOMBRE", SqlDbType.VarChar, nombre),
                new Parametros("@DESCRIPCION", SqlDbType.VarChar, descripcion),
                new Parametros("@PERIODO_MESES", SqlDbType.Int, periodoMeses),
                new Parametros("@FECHA_APLICACION", SqlDbType.Date, fechaAplicacion),
                new Parametros("@FECHA_PROXIMA", SqlDbType.Date, fechaProxima)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_VACUNA_APLICADA", parametros);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }
    }
}