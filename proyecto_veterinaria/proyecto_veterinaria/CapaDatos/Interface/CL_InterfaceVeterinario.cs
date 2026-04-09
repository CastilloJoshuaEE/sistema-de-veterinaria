using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IVeterinario
    {
        DataTable ObtenerVeterinarios();
        DataTable ObtenerVeterinarioPorCedula(string cedula);
        DataTable ObtenerVeterinariosPorNombre(string nombre);
        DataTable ObtenerVeterinariosPorEspecialidad(string especialidad);
        bool InsertarVeterinario(string cedula, string nombre, string apellido, string telefono,
                               int idEspecialidad, decimal pagoMensual,
                               string direccion = null, string correo = null);

        bool ActualizarVeterinario(int idVeterinario, string cedula, string nombre, string apellido,
                                  string telefono, int idEspecialidad, decimal pagoMensual,
                                  string direccion = null, string correo = null);
        bool EliminarVeterinario(int idVeterinario);
        DataTable ObtenerVeterinariosPorServicio(int idServicio);
    }

    public class CL_InterfaceVeterinario : IVeterinario
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerVeterinarios()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIOS", new List<Parametros>());
        }

        public DataTable ObtenerVeterinarioPorCedula(string cedula)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@CEDULA", SqlDbType.VarChar, cedula));
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIO_POR_CEDULA", lista_parameters);
        }

        public bool InsertarVeterinario(string cedula, string nombre, string apellido, string telefono,
                           int idEspecialidad, decimal pagoMensual,
                           string direccion = null, string correo = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@CEDULA", SqlDbType.VarChar, cedula));
            lista_parameters.Add(new Parametros("@NOMBRE", SqlDbType.VarChar, nombre));
            lista_parameters.Add(new Parametros("@APELLIDO", SqlDbType.VarChar, apellido));
            lista_parameters.Add(new Parametros("@TELEFONO", SqlDbType.VarChar, telefono));
            lista_parameters.Add(new Parametros("@ID_ESPECIALIDAD", SqlDbType.Int, idEspecialidad));
            lista_parameters.Add(new Parametros("@PAGO_MENSUAL", SqlDbType.Decimal, pagoMensual));
            lista_parameters.Add(new Parametros("@DIRECCION", SqlDbType.VarChar, direccion ?? (object)DBNull.Value));
            lista_parameters.Add(new Parametros("@CORREO_ELECTRONICO", SqlDbType.VarChar, correo ?? (object)DBNull.Value));

            var resultado = obj_db.ejecutaSP_Query("SP_INSERTAR_VETERINARIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ID_VETERINARIO"]) > 0;
        }

        public bool ActualizarVeterinario(int idVeterinario, string cedula, string nombre, string apellido,
                              string telefono, int idEspecialidad, decimal pagoMensual,
                              string direccion = null, string correo = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_VETERINARIO", SqlDbType.Int, idVeterinario));
            lista_parameters.Add(new Parametros("@CEDULA", SqlDbType.VarChar, cedula));
            lista_parameters.Add(new Parametros("@NOMBRE", SqlDbType.VarChar, nombre));
            lista_parameters.Add(new Parametros("@APELLIDO", SqlDbType.VarChar, apellido));
            lista_parameters.Add(new Parametros("@TELEFONO", SqlDbType.VarChar, telefono));
            lista_parameters.Add(new Parametros("@ID_ESPECIALIDAD", SqlDbType.Int, idEspecialidad));
            lista_parameters.Add(new Parametros("@PAGO_MENSUAL", SqlDbType.Decimal, pagoMensual));
            lista_parameters.Add(new Parametros("@DIRECCION", SqlDbType.VarChar, direccion ?? (object)DBNull.Value));
            lista_parameters.Add(new Parametros("@CORREO_ELECTRONICO", SqlDbType.VarChar, correo ?? (object)DBNull.Value));

            var resultado = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_VETERINARIO", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }

        public bool EliminarVeterinario(int idVeterinario)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_VETERINARIO", SqlDbType.Int, idVeterinario));
            return obj_db.ejecutaSP_NonQuery("SP_ELIMINAR_VETERINARIO", lista_parameters);
        }

        public DataTable ObtenerVeterinarioPorId(int idVeterinario)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_VETERINARIO", SqlDbType.Int, idVeterinario));
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIO_POR_ID", lista_parameters);
        }

        public DataTable ObtenerVeterinariosPorNombre(string nombre)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@NOMBRE", SqlDbType.VarChar, $"%{nombre}%"));
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIOS_POR_NOMBRE", lista_parameters);
        }

        public DataTable ObtenerVeterinariosPorEspecialidad(string especialidad)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@NOMBRE_ESPECIALIDAD", SqlDbType.VarChar, $"%{especialidad}%"));
            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIOS_POR_ESPECIALIDAD", lista_parameters);
        }
        public DataTable ObtenerVeterinariosPorServicio(int idServicio)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_SERVICIO", SqlDbType.Int, idServicio)
            };

            return obj_db.ejecutaSP_Query("SP_OBTENER_VETERINARIOS_POR_SERVICIO", parametros);
        }
    }
}