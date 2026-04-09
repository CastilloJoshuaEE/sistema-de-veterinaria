using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IFichaMedica
    {
        DataTable ObtenerFichaMedica(int idMascota);
        bool ActualizarFichaMedica(int idMascota, string alergias, string enfermedadesCronicas, string observaciones);
    }


    public class CL_InterfaceFichaMedica : IFichaMedica
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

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
                new Parametros("@ALERGIAS", SqlDbType.VarChar, alergias ?? (object)DBNull.Value),
                new Parametros("@ENFERMEDADES_CRONICAS", SqlDbType.VarChar, enfermedadesCronicas ?? (object)DBNull.Value),
                new Parametros("@OBSERVACIONES", SqlDbType.Text, observaciones ?? (object)DBNull.Value)
            };
            return obj_db.ejecutaSP_NonQuery("SP_ACTUALIZAR_FICHA_MEDICA", lista_parameters);
        }
    }
}

