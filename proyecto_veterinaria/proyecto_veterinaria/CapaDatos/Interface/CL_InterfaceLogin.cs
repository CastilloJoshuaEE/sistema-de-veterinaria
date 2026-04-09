using CapaDatos.SQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos.Interface
{
    public interface ILogin
    {
        bool ValidarCredenciales(string username, string password);
        bool ExisteUsuario(string username);
        bool RegistrarUsuario(string username, string password, string correo, string rol = "ADMINISTRADOR");
        DataTable ObtenerUsuario(string username);
    }

    public class CL_InterfaceLogin : ILogin
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public bool ValidarCredenciales(string username, string password)
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@NOMBRE_USUARIO", SqlDbType.VarChar, username),
                new Parametros("@CONTRASENA", SqlDbType.VarChar, password)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_VALIDAR_USUARIO", lista_parametros);
            return resultado.Rows.Count > 0;
        }

        public bool ExisteUsuario(string username)
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@NOMBRE_USUARIO", SqlDbType.VarChar, username)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_EXISTE_USUARIO", lista_parametros);
            return resultado.Rows.Count > 0;
        }

        public bool RegistrarUsuario(string username, string password, string correo, string rol = "ADMINISTRADOR")
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@NOMBRE_USUARIO", SqlDbType.VarChar, username),
                new Parametros("@CONTRASENA", SqlDbType.VarChar, password),
                new Parametros("@CORREO_ELECTRONICO", SqlDbType.VarChar, correo),
                new Parametros("@ROL", SqlDbType.VarChar, rol)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_INSERTAR_USUARIO", lista_parametros);
            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0]["ID_USUARIO"]) > 0;
        }

        public DataTable ObtenerUsuario(string username)
        {
            List<Parametros> lista_parametros = new List<Parametros>
            {
                new Parametros("@NOMBRE_USUARIO", SqlDbType.VarChar, username)
            };

            return obj_db.ejecutaSP_Query("SP_OBTENER_USUARIO", lista_parametros);
        }
    }
}