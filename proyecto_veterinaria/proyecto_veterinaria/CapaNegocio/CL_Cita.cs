using CapaDatos.Interface;
using System;
using System.Data;

namespace CapaNegocio
{
    public class CL_Cita
    {
        private int id;
        private int idCliente;
        private string idsMascotas;
        private int idServicio;
        private DateTime fechaHora;
        private string estado;
        private string observaciones;

        private CL_InterfaceCita obj_cita = new CL_InterfaceCita();

        public CL_Cita() { }

        public CL_Cita(int id, int idCliente, string idsMascotas, int idServicio, DateTime fechaHora, string estado, string observaciones)
        {
            this.id = id;
            this.idCliente = idCliente;
            this.idsMascotas = idsMascotas;
            this.idServicio = idServicio;
            this.fechaHora = fechaHora;
            this.estado = estado;
            this.observaciones = observaciones;
        }

        // Propiedades
        public int Id { get => id; set => id = value; }
        public int IdCliente { get => idCliente; set => idCliente = value; }
        public string IdsMascotas { get => idsMascotas; set => idsMascotas = value; }
        public int IdServicio { get => idServicio; set => idServicio = value; }
        public DateTime FechaHora { get => fechaHora; set => fechaHora = value; }
        public string Estado { get => estado; set => estado = value; }
        public string Observaciones { get => observaciones; set => observaciones = value; }

        public DataTable ObtenerCitasPorFecha(DateTime fecha)
        {
            return obj_cita.ObtenerCitasPorFecha(fecha);
        }

        public int AgendarCita()
        {
            return obj_cita.AgendarCita(idCliente, idServicio, fechaHora, observaciones, idsMascotas);
        }

        public bool ActualizarEstadoCita(string nuevoEstado)
        {
            return obj_cita.ActualizarEstadoCita(id, nuevoEstado);
        }

        public bool ActualizarCitaCompleta()
        {
            return obj_cita.ActualizarCitaCompleta(id, idCliente, idServicio, fechaHora, estado, observaciones, idsMascotas);
        }

        public bool EliminarCitaCompleta(int idCita)
        {
            return obj_cita.EliminarCitaCompleta(idCita);
        }

        public bool CancelarCita(int idCita, string motivo)
        {
            return obj_cita.CancelarCita(idCita, motivo);
        }

        public bool VerificarMascotasPendientes(int idCita)
        {
            return obj_cita.VerificarMascotasPendientes(idCita);
        }

        public DataTable ObtenerTodasLasCitas()
        {
            return obj_cita.ObtenerTodasLasCitas();
        }

        public DataTable ObtenerCitasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            return obj_cita.ObtenerCitasPorRangoFechas(fechaInicio, fechaFin);
        }

        public DataTable ObtenerMascotasAsignadas(int idCita)
        {
            return obj_cita.ObtenerMascotasAsignadas(idCita);
        }

        public DataTable ObtenerMascotasNoAsignadas(int idCita, int idCliente)
        {
            return obj_cita.ObtenerMascotasNoAsignadas(idCita, idCliente);
        }

        public bool AsignarMascotas(int idCita, string idsMascotas)
        {
            return obj_cita.AsignarMascotas(idCita, idsMascotas);
        }

        public bool QuitarMascota(int idAsignacion)
        {
            return obj_cita.QuitarMascota(idAsignacion);
        }

        public DataTable ObtenerCitaCompleta(int idCita)
        {
            return obj_cita.ObtenerCitaCompleta(idCita);
        }

        public DataTable ObtenerCitasPorServicioYVeterinario(int idServicio, int idVeterinario, string estado)
        {
            return obj_cita.ObtenerCitasPorServicioYVeterinario(idServicio, idVeterinario, estado);
        }
        public DataTable ObtenerMascotasPendientesPorCita(int idCita)
        {
            return obj_cita.ObtenerMascotasPendientesPorCita(idCita);
        }

        public bool MascotaTieneAtencionCompleta(int idCita, int idMascota)
        {
            return obj_cita.MascotaTieneAtencionCompleta(idCita, idMascota);
        }
    }
}