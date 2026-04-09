using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_Login
    {
        private CL_InterfaceLogin obj_login = new CL_InterfaceLogin();

        public bool ValidarCredenciales(string username, string password)
        {
            if (string.IsNullOrEmpty(username)) throw new ArgumentException("El nombre de usuario no puede estar vacío");
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("La contraseña no puede estar vacía");

            return obj_login.ValidarCredenciales(username, password);
        }

        public bool ExisteUsuario(string username)
        {
            if (string.IsNullOrEmpty(username)) throw new ArgumentException("El nombre de usuario no puede estar vacío");

            return obj_login.ExisteUsuario(username);
        }

        public bool RegistrarUsuario(string username, string password, string correo, string rol = "ADMINISTRADOR")
        {
            if (string.IsNullOrEmpty(username)) throw new ArgumentException("El nombre de usuario no puede estar vacío");
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("La contraseña no puede estar vacía");
            if (string.IsNullOrEmpty(correo)) throw new ArgumentException("El correo electrónico no puede estar vacío");
            if (password.Length < 6) throw new ArgumentException("La contraseña debe tener al menos 6 caracteres");

            return obj_login.RegistrarUsuario(username, password, correo, rol);
        }

        public DataTable ObtenerUsuario(string username)
        {
            if (string.IsNullOrEmpty(username)) throw new ArgumentException("El nombre de usuario no puede estar vacío");

            return obj_login.ObtenerUsuario(username);
        }

        public string ObtenerRolUsuario(string username)
        {
            DataTable dt = ObtenerUsuario(username);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["ROL"].ToString();
            }
            return null;
        }
    }
}