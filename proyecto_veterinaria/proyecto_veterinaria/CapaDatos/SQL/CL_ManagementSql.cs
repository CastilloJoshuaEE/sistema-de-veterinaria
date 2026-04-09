using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace CapaDatos.SQL
{
    public class CL_ManagementSql
    {
        private ConnectionDB conn = new ConnectionDB();

        // Método para ejecutar SP que retorna datos (SELECT).
        public DataTable ejecutaSP_Query(string nombre_sp, List<Parametros> lista_parametros)
        {
            var comando = new SqlCommand(nombre_sp, conn.OpenConnection());
            comando.CommandType = CommandType.StoredProcedure;

            foreach (var parametro in lista_parametros)
            {
                comando.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
            }

            using (var tabla = new DataTable())
            {
                SqlDataReader reader = comando.ExecuteReader();
                tabla.Load(reader);
                reader.Dispose();
                conn.CloseConnection();
                return tabla;
            }
        }

        // Método para ejecutar SP que no retornan datos (INSERT, UPDATE, DELETE).
        public bool ejecutaSP_NonQuery(string nombre_sp, List<Parametros> lista_parametros)
        {
            try
            {
                using (var comando = new SqlCommand(nombre_sp, conn.OpenConnection()))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    foreach (var parametro in lista_parametros)
                    {
                        comando.Parameters.Add(parametro.Nombre, parametro.TipoDato).Value = parametro.Valor ?? DBNull.Value;
                    }

                    // Agregar parámetro de retorno
                    var returnParameter = comando.Parameters.Add("@ReturnVal", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;

                    comando.ExecuteNonQuery();
                    conn.CloseConnection();

                    // Verificar el valor de retorno del SP
                    return (int)returnParameter.Value == 1;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ejecutaSP_NonQuery: {ex.Message}");
                conn.CloseConnection();
                return false;
            }
        }
        // Método para ejecutar SP que retorna un DataSet
        public DataSet ejecutaSP_DataSet(string nombreSP, List<Parametros> parametros)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conexion = conn.OpenConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(nombreSP, conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Agregar parámetros
                        foreach (Parametros param in parametros)
                        {
                            cmd.Parameters.Add(param.Nombre, param.TipoDato).Value = param.Valor ?? DBNull.Value;
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ejecutaSP_DataSet: {ex.Message}");
            }
            finally
            {
                conn.CloseConnection();
            }

            return ds;
        }

    }
}

