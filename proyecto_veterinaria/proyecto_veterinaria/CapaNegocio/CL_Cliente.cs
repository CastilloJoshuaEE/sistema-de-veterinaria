using System;
using System.Data;
using CapaDatos.Interface;
using System.Text.RegularExpressions;

namespace CapaNegocio
{
    public class CL_Cliente : CL_Persona
    {
        private readonly CL_InterfaceCliente obj_cliente = new CL_InterfaceCliente();

        public CL_Cliente() : base(0, string.Empty, string.Empty, string.Empty, string.Empty) { }

        public CL_Cliente(int id, string nombre, string apellido, string telefono, string correo)
            : base(id, nombre, apellido, telefono, correo) { }

        public override bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return false;

            return Regex.IsMatch(telefono, @"^[0-9]{7,15}$");
        }

        public DataTable ObtenerClientes() => obj_cliente.ObtenerClientes();

        public DataTable ObtenerClientePorCedula(string cedula) => obj_cliente.ObtenerClientePorCedula(cedula);

        public bool RegistrarCliente(string cedula, string nombre, string apellido, string telefono,
                                   string direccion = null, string correo = null)
        {
            if (!ValidarTelefono(telefono))
                throw new ArgumentException("Teléfono no válido");

            return obj_cliente.InsertarCliente(cedula, nombre, apellido, telefono, direccion, correo);
        }

        public bool ActualizarCliente(int idCliente, string cedula, string nombre, string apellido,
                                     string telefono, string direccion = null, string correo = null)
        {
            if (!ValidarTelefono(telefono))
                throw new ArgumentException("Teléfono no válido");

            return obj_cliente.ActualizarCliente(idCliente, cedula, nombre, apellido, telefono, direccion, correo);
        }

        public bool EliminarCliente(int idCliente) => obj_cliente.EliminarCliente(idCliente);

        public DataTable ObtenerClientePorId(int idCliente) => obj_cliente.ObtenerClientePorId(idCliente);

        public DataTable ObtenerClientesPorNombre(string nombre) => obj_cliente.ObtenerClientesPorNombre(nombre);

        public DataTable ObtenerClientesPorMascota(string nombreMascota, string nombreCliente = null)
            => obj_cliente.ObtenerClientesPorMascota(nombreMascota, nombreCliente);
    }
}