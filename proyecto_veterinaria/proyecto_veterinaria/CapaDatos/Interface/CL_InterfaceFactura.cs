using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.SQL;

namespace CapaDatos.Interface
{
    public interface IFactura
    {
        DataTable ObtenerFacturasPorCedula(string cedulaCliente);
        DataSet ObtenerDetalleFacturaCompleto(int idFactura);
        int GenerarFacturaAtencion(int idAtencionMedica, string metodoPago, string cuentaOrigen = null, string cuentaDestino = null);
    }
    public class CL_InterfaceFactura : IFactura
    {
        private CL_ManagementSql obj_db = new CL_ManagementSql();

        public DataTable ObtenerFacturasPorCedula(string cedulaCliente)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@CEDULA_CLIENTE", SqlDbType.VarChar, cedulaCliente)
            };
            return obj_db.ejecutaSP_Query("SP_OBTENER_FACTURAS_POR_CEDULA", parametros);
        }

       

        public int GenerarFacturaAtencion(int idAtencionMedica, string metodoPago, string cuentaOrigen, string cuentaDestino)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_ATENCION_MEDICA", SqlDbType.Int, idAtencionMedica),
                new Parametros("@METODO", SqlDbType.VarChar, metodoPago)
            };

            if (metodoPago == "TRANSFERENCIA BANCARIA")
            {
                parametros.Add(new Parametros("@CUENTA_ORIGEN", SqlDbType.VarChar,
                    string.IsNullOrEmpty(cuentaOrigen) ? (object)DBNull.Value : cuentaOrigen));
                parametros.Add(new Parametros("@CUENTA_DESTINO", SqlDbType.VarChar,
                    string.IsNullOrEmpty(cuentaDestino) ? (object)DBNull.Value : cuentaDestino));
            }

            var resultado = obj_db.ejecutaSP_Query("SP_GENERAR_FACTURA_ATENCION", parametros);
            return resultado.Rows.Count > 0 ? Convert.ToInt32(resultado.Rows[0]["ID_FACTURA"]) : -1;
        }
        public DataSet ObtenerDetalleFacturaCompleto(int idFactura)
        {
            List<Parametros> parametros = new List<Parametros>
            {
                new Parametros("@ID_FACTURA", SqlDbType.Int, idFactura)
            };
            return obj_db.ejecutaSP_DataSet("SP_OBTENER_DETALLE_FACTURA", parametros);
        }
       
    }
}