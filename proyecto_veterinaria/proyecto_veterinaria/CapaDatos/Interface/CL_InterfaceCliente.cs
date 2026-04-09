using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface ICliente
    {
        DataTable ObtenerClientes();
        DataTable ObtenerCedulasClientes();
        DataTable ObtenerClientePorCedula(string cedula);
        DataTable ObtenerClientesPorNombre(string nombre);
        DataTable ObtenerClientesPorMascota(string nombreMascota, string nombreCliente = null);
        bool InsertarCliente(string cedula, string nombre, string apellido, string telefono, string direccion = null, string correo = null);
        bool ActualizarCliente(int idCliente, string cedula, string nombre, string apellido, string telefono, string direccion = null, string correo = null);
        bool EliminarCliente(int idCliente);
    }

    public class CL_InterfaceCliente : ICliente
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerClientes()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_CLIENTES", new List<Parametros>());
        }

        public DataTable ObtenerClientePorCedula(string cedula)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@CEDULA", SqlDbType.VarChar, cedula));
            return obj_db.ejecutaSP_Query("SP_OBTENER_CLIENTE_POR_CEDULA", lista_parameters);
        }
        public DataTable ObtenerCedulasClientes()
        {
            return obj_db.ejecutaSP_Query("SP_OBTENER_CEDULAS_CLIENTES", new List<Parametros>());
        }
        public bool InsertarCliente(string cedula, string nombre, string apellido, string telefono, string direccion = null, string correo = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@CEDULA", SqlDbType.VarChar, cedula));
            lista_parameters.Add(new Parametros("@NOMBRE", SqlDbType.VarChar, nombre));
            lista_parameters.Add(new Parametros("@APELLIDO", SqlDbType.VarChar, apellido));
            lista_parameters.Add(new Parametros("@TELEFONO", SqlDbType.VarChar, telefono));
            lista_parameters.Add(new Parametros("@DIRECCION", SqlDbType.VarChar, direccion ?? (object)DBNull.Value));
            lista_parameters.Add(new Parametros("@CORREO_ELECTRONICO", SqlDbType.VarChar, correo ?? (object)DBNull.Value));

            var resultado = obj_db.ejecutaSP_Query("SP_INSERTAR_CLIENTE", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ID_CLIENTE"]) > 0;
        }

        public bool ActualizarCliente(int idCliente, string cedula, string nombre, string apellido, string telefono, string direccion = null, string correo = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente));
            lista_parameters.Add(new Parametros("@CEDULA", SqlDbType.VarChar, cedula));
            lista_parameters.Add(new Parametros("@NOMBRE", SqlDbType.VarChar, nombre));
            lista_parameters.Add(new Parametros("@APELLIDO", SqlDbType.VarChar, apellido));
            lista_parameters.Add(new Parametros("@TELEFONO", SqlDbType.VarChar, telefono));
            lista_parameters.Add(new Parametros("@DIRECCION", SqlDbType.VarChar, direccion ?? (object)DBNull.Value));
            lista_parameters.Add(new Parametros("@CORREO_ELECTRONICO", SqlDbType.VarChar, correo ?? (object)DBNull.Value));

            var resultado = obj_db.ejecutaSP_Query("SP_ACTUALIZAR_CLIENTE", lista_parameters);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["FILAS_AFECTADAS"]) > 0;
        }

        public bool EliminarCliente(int idCliente)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente));
            return obj_db.ejecutaSP_NonQuery("SP_ELIMINAR_CLIENTE", lista_parameters);
        }
        public DataTable ObtenerClientePorId(int idCliente)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente));
            return obj_db.ejecutaSP_Query("SP_OBTENER_CLIENTE_POR_ID", lista_parameters);
        }
        public DataTable ObtenerClientesPorNombre(string nombre)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@NOMBRE", SqlDbType.VarChar, $"%{nombre}%"));

            return obj_db.ejecutaSP_Query("SP_OBTENER_CLIENTES_POR_NOMBRE", lista_parameters);
        }

        public DataTable ObtenerClientesPorMascota(string nombreMascota, string nombreCliente = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>();
            lista_parameters.Add(new Parametros("@NOMBRE_MASCOTA", SqlDbType.VarChar, $"%{nombreMascota}%"));

            if (!string.IsNullOrEmpty(nombreCliente))
            {
                lista_parameters.Add(new Parametros("@NOMBRE_CLIENTE", SqlDbType.VarChar, $"%{nombreCliente}%"));
            }

            return obj_db.ejecutaSP_Query("SP_OBTENER_CLIENTES_POR_MASCOTA", lista_parameters);
        }
    }
}