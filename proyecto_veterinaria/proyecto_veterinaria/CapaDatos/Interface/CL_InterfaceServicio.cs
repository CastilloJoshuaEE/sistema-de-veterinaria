using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IServicio
    {
        DataTable ObtenerServicios();
        DataTable ObtenerServiciosActivos();
        DataTable ObtenerServicioPorId(int idServicio);
        bool InsertarServicio(string nombre, string descripcion, decimal precio, int duracion, bool estado);
        bool ActualizarServicio(int idServicio, string nombre, string descripcion, decimal precio, int duracion, bool estado);
        bool CambiarEstadoServicio(int idServicio, bool estado);
        bool EliminarServicioCompleto(int idServicio);
        // Métodos para gestión de veterinarios asignados
        DataTable ObtenerVeterinariosAsignados(int idServicio);
        DataTable ObtenerVeterinariosNoAsignados(int idServicio);
        bool AsignarVeterinario(int idServicio, int idVeterinario);
        bool AsignarMultiplesVeterinarios(int idServicio, string idsVeterinarios);
        bool EliminarAsignacionVeterinario(int idAsignacion);
    }

    public class CL_InterfaceServicio : IServicio
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerServicios()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_SERVICIOS", new List<Parametros>());
        }

        public DataTable ObtenerServiciosActivos()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_SERVICIOS_ACTIVOS", new List<Parametros>());
        }

        public DataTable ObtenerServicioPorId(int idServicio)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            return obj_db.ejecutaSP_Query("SP_OBTENER_SERVICIO_POR_ID", lista_parameters);
        }

        public bool InsertarServicio(string nombre, string descripcion, decimal precio, int duracion, bool estado)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@NOMBRE_SERVICIO", SqlDbType.VarChar, nombre));
            lista_parameters.Add(new Parametros("@DESCRIPCION", SqlDbType.VarChar, descripcion));
            lista_parameters.Add(new Parametros("@PRECIO", SqlDbType.Decimal, precio));
            lista_parameters.Add(new Parametros("@DURACION_ESTIMADA", SqlDbType.Int, duracion));
            lista_parameters.Add(new Parametros("@ESTADO", SqlDbType.Bit, estado));

            var resultado = obj_db.ejecutaSP_Query("SP_INSERTAR_SERVICIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ID_SERVICIO"]) > 0;
        }

        public bool ActualizarServicio(int idServicio, string nombre, string descripcion, decimal precio, int duracion, bool estado)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            lista_parameters.Add(new Parametros("@NOMBRE_SERVICIO", SqlDbType.VarChar, nombre));
            lista_parameters.Add(new Parametros("@DESCRIPCION", SqlDbType.VarChar, descripcion));
            lista_parameters.Add(new Parametros("@PRECIO", SqlDbType.Decimal, precio));
            lista_parameters.Add(new Parametros("@DURACION_ESTIMADA", SqlDbType.Int, duracion));
            lista_parameters.Add(new Parametros("@ESTADO", SqlDbType.Bit, estado));
            var resultado = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_SERVICIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }

        public bool CambiarEstadoServicio(int idServicio, bool estado)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            lista_parameters.Add(new Parametros("@ESTADO", SqlDbType.Bit, estado));

            var resultado = obj_db.ejecutaSP_Query("SP_CAMBIAR_ESTADO_SERVICIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }

        public DataTable ObtenerVeterinariosAsignados(int idServicio)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIOS_POR_SERVICIO", lista_parameters);
        }

        public DataTable ObtenerVeterinariosNoAsignados(int idServicio)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIOS_NO_ASIGNADOS", lista_parameters);
        }

        public bool AsignarVeterinario(int idServicio, int idVeterinario)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            lista_parameters.Add(new Parametros("@ID_VETERINARIO", SqlDbType.Int, idVeterinario));

            var resultado = obj_db.ejecutaSP_Query("SP_ASIGNAR_VETERINARIO_SERVICIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["RESULTADO"]) > 0;
        }

        public bool AsignarMultiplesVeterinarios(int idServicio, string idsVeterinarios)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio));
            lista_parameters.Add(new Parametros("@IDS_VETERINARIOS", SqlDbType.VarChar, idsVeterinarios));

            var resultado = obj_db.ejecutaSP_Query("SP_ASIGNAR_MULTIPLES_VETERINARIOS", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ASIGNACIONES_REALIZADAS"]) > 0;
        }

        public bool EliminarAsignacionVeterinario(int idAsignacion)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO_VETERINARIO", SqlDbType.Int, idAsignacion));

            var resultado = obj_db.ejecutaSP_Query("SP_ELIMINAR_ASIGNACION_VETERINARIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }
        public bool EliminarServicioCompleto(int idServicio)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio)); // <-- parámetro corregido

            var resultado = obj_db.ejecutaSP_Query("SP_ELIMINAR_SERVICIO_COMPLETO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["RESULTADO"]) > 0;
        }

    }
}