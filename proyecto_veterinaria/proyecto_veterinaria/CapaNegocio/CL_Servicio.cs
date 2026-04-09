using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_Servicio
    {
        private int id;
        private string nombre;
        private string descripcion;
        private decimal precio;
        private int duracion;
        private bool estado;

        private CL_InterfaceServicio obj_servicio = new CL_InterfaceServicio();

        public CL_Servicio()
        {
        }

        public CL_Servicio(int id, string nombre, string descripcion, decimal precio, int duracion, bool estado)
        {
            this.id = id;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.precio = precio;
            this.duracion = duracion;
            this.estado = estado;
        }

        // Propiedades públicas
        public int IdServicio { get; set; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public decimal Precio { get => precio; set => precio = value; }
        public int Duracion { get => duracion; set => duracion = value; }
        public bool Estado { get => estado; set => estado = value; }

        public DataTable ObtenerServicios()
        {
            return obj_servicio.ObtenerServicios();
        }

        public DataTable ObtenerServiciosActivos()
        {
            return obj_servicio.ObtenerServiciosActivos();
        }

        public DataTable ObtenerServicioPorId(int idServicio)
        {
            return obj_servicio.ObtenerServicioPorId(idServicio);
        }

        public bool RegistrarServicio()
        {
            return obj_servicio.InsertarServicio(nombre, descripcion, precio, duracion, estado);
        }

        public bool ActualizarServicio()
        {
            return obj_servicio.ActualizarServicio(IdServicio, nombre, descripcion, precio, duracion, estado);
        }

        public bool EliminarServicio()
        {
            return obj_servicio.EliminarServicioCompleto(IdServicio);

        }
        public bool CambiarEstadoServicio(bool nuevoEstado)
        {
            return obj_servicio.CambiarEstadoServicio(id, nuevoEstado);
        }

        // Métodos para gestión de veterinarios asignados
        public DataTable ObtenerVeterinariosAsignados(int idServicio)
        {
            return obj_servicio.ObtenerVeterinariosAsignados(idServicio);
        }

        public DataTable ObtenerVeterinariosNoAsignados(int idServicio)
        {
            return obj_servicio.ObtenerVeterinariosNoAsignados(idServicio);
        }

        public bool AsignarVeterinario(int idServicio, int idVeterinario)
        {
            return obj_servicio.AsignarVeterinario(idServicio, idVeterinario);
        }

        public bool AsignarMultiplesVeterinarios(int idServicio, string idsVeterinarios)
        {
            return obj_servicio.AsignarMultiplesVeterinarios(idServicio, idsVeterinarios);
        }

        public bool EliminarAsignacionVeterinario(int idAsignacion)
        {
            return obj_servicio.EliminarAsignacionVeterinario(idAsignacion);
        }
    }
}