using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_Factura
    {
        private CL_InterfaceFactura obj_factura = new CL_InterfaceFactura();

        public DataTable ObtenerFacturasPorCedula(string cedulaCliente)
        {
            return obj_factura.ObtenerFacturasPorCedula(cedulaCliente);
        }

        public DataSet ObtenerDetalleFactura(int idFactura)
        {
            return obj_factura.ObtenerDetalleFacturaCompleto(idFactura);
        }

        public int GenerarFacturaAtencion(int idAtencionMedica, string metodoPago, string cuentaOrigen = null, string cuentaDestino = null)
        {
            return obj_factura.GenerarFacturaAtencion(idAtencionMedica, metodoPago, cuentaOrigen, cuentaDestino);
        }
    }
}