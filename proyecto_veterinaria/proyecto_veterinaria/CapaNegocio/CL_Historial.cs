using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_Historial
    {
        private int id;
        private int idMascota;
        private int? idCita;
        private DateTime fecha;
        private int? idAtencionMedica;

        private CL_InterfaceHistorial obj_historial = new CL_InterfaceHistorial();

        public CL_Historial()
        {
        }

        public CL_Historial(int id, int idMascota, int? idCita, DateTime fecha, int? idAtencionMedica)
        {
            this.id = id;
            this.idMascota = idMascota;
            this.idCita = idCita;
            this.fecha = fecha;
            this.idAtencionMedica = idAtencionMedica;
        }

        // Propiedades públicas
        public int Id { get => id; set => id = value; }
        public int IdMascota { get => idMascota; set => idMascota = value; }
        public int? IdCita { get => idCita; set => idCita = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public int? IdAtencionMedica { get => idAtencionMedica; set => idAtencionMedica = value; }

        // Métodos
        public DataTable ObtenerHistorialPorMascota(int idMascota)
        {
            return obj_historial.ObtenerHistorialPorMascota(idMascota);
        }

        public bool RegistrarHistorialMedico(int idMascota, int? idCita, int? idAtencionMedica)
        {
            return obj_historial.RegistrarHistorialMedico(idMascota, idCita, idAtencionMedica);
        }

        public DataTable ObtenerHistorialCompleto(int idMascota)
        {
            return obj_historial.ObtenerHistorialCompletoPorMascota(idMascota);
        }
        public DataTable ObtenerVacunasPorMascota(int idMascota)
        {
            return obj_historial.ObtenerVacunasPorMascota(idMascota);
        }
    }
}