using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IMascota
    {
        DataTable ObtenerMascotasPorCliente(int idCliente);
        DataTable ObtenerMascotaPorId(int idMascota);
        int InsertarMascota(int idCliente, string nombre, string especie, string raza = null, char sexo = ' ', DateTime? fechaNacimiento = null, decimal? peso = null, string color = null, byte[] foto = null);
        bool ActualizarMascota(int idMascota, int idCliente, string nombre, string especie, string raza = null, char sexo = ' ', DateTime? fechaNacimiento = null, decimal? peso = null, string color = null, byte[] foto = null);
        bool EliminarMascota(int idMascota);
        DataTable ObtenerFichaMedica(int idMascota);
        bool ActualizarFichaMedica(int idMascota, string alergias, string enfermedadesCronicas, string observaciones);
        byte[] ObtenerFotoMascota(int idMascota);

    }

    public class CL_InterfaceMascota : IMascota
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerMascotasPorCliente(int idCliente)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_MASCOTAS_POR_CLIENTE", lista_parameters);
        }

        public DataTable ObtenerMascotaPorId(int idMascota)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_MASCOTA_POR_ID", lista_parameters);
        }

        public int InsertarMascota(int idCliente, string nombre, string especie, string raza = null, char sexo = ' ', DateTime? fechaNacimiento = null, decimal? peso = null, string color = null, byte[] foto = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente),
                new Parametros("@NOMBRE", SqlDbType.VarChar, nombre),
                new Parametros("@ESPECIE", SqlDbType.VarChar, especie),
                new Parametros("@RAZA", SqlDbType.VarChar, raza ?? (object)DBNull.Value),
                new Parametros("@SEXO", SqlDbType.Char, sexo == ' ' ? (object)DBNull.Value : sexo),
                new Parametros("@FECHA_NACIMIENTO", SqlDbType.Date, fechaNacimiento ?? (object)DBNull.Value),
                new Parametros("@PESO", SqlDbType.Decimal, peso ?? (object)DBNull.Value),
                new Parametros("@COLOR", SqlDbType.VarChar, color ?? (object)DBNull.Value),
                new Parametros("@FOTO", SqlDbType.VarBinary, foto ?? (object)DBNull.Value)
            };

            var resultado = obj_db.ejecutaSP_Query("SP_INSERTAR_MASCOTA", lista_parameters);
            return resultado.Rows.Count > 0 ? Convert.ToInt32(resultado.Rows[0]["ID_MASCOTA"]) : -1;
        }

        public bool ActualizarMascota(int idMascota, int idCliente, string nombre, string especie, string raza = null, char sexo = ' ', DateTime? fechaNacimiento = null, decimal? peso = null, string color = null, byte[] foto = null)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
                new Parametros("@ID_CLIENTE", SqlDbType.Int, idCliente),
                new Parametros("@NOMBRE", SqlDbType.VarChar, nombre),
                new Parametros("@ESPECIE", SqlDbType.VarChar, especie),
                new Parametros("@RAZA", SqlDbType.VarChar, string.IsNullOrEmpty(raza) ? (object)DBNull.Value : raza),
                new Parametros("@SEXO", SqlDbType.Char, sexo == ' ' ? (object)DBNull.Value : sexo),
                new Parametros("@FECHA_NACIMIENTO", SqlDbType.Date, fechaNacimiento ?? (object)DBNull.Value),
                new Parametros("@PESO", SqlDbType.Decimal, peso ?? (object)DBNull.Value),
                new Parametros("@COLOR", SqlDbType.VarChar, string.IsNullOrEmpty(color) ? (object)DBNull.Value : color),
                new Parametros("@FOTO", SqlDbType.VarBinary, foto ?? (object)DBNull.Value)
            };

            try
            {
                var resultado = obj_db.ejecutaSP_NonQuery("SP_ACTUALIZAR_MASCOTA", lista_parameters);
                return resultado;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar mascota: {ex.Message}");
                return false;
            }
        }

        public bool EliminarMascota(int idMascota)
        {
            List<Parametros> lista_parameters = new List<Parametros>
        {
            new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
        };

            var resultado = obj_db.ejecutaSP_NonQuery("SP_ELIMINAR_MASCOTA", lista_parameters);
            return resultado;
        }
        public DataTable ObtenerFichaMedica(int idMascota)
        {
            List<Parametros> lista_parameters = new List<Parametros>
        {
            new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
        };
            return obj_db.ejecutaSP_Query("SP_OBTENER_FICHA_MEDICA", lista_parameters);
        }

        public bool ActualizarFichaMedica(int idMascota, string alergias, string enfermedadesCronicas, string observaciones)
        {
            List<Parametros> lista_parameters = new List<Parametros>
    {
        new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota),
        new Parametros("@ALERGIAS", SqlDbType.VarChar,
            string.IsNullOrEmpty(alergias) ? (object)DBNull.Value : alergias),
        new Parametros("@ENFERMEDADES_CRONICAS", SqlDbType.VarChar,
            string.IsNullOrEmpty(enfermedadesCronicas) ? (object)DBNull.Value : enfermedadesCronicas),
        new Parametros("@OBSERVACIONES", SqlDbType.Text,
            string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones)
    };

            try
            {
                var resultado = obj_db.ejecutaSP_NonQuery("SP_ACTUALIZAR_FICHA_MEDICA", lista_parameters);
                return resultado;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar ficha médica: {ex.Message}");
                return false;
            }
        }
        public byte[] ObtenerFotoMascota(int idMascota)
        {
            List<Parametros> lista_parameters = new List<Parametros>
            {
                new Parametros("@ID_MASCOTA", SqlDbType.Int, idMascota)
            };

            DataTable resultado = obj_db.ejecutaSP_Query("SP_OBTENER_FOTO_MASCOTA", lista_parameters);

            if (resultado.Rows.Count > 0 && resultado.Rows[0]["FOTO"] != DBNull.Value)
            {
                return (byte[])resultado.Rows[0]["FOTO"];
            }

            return null;
        }


    }
}