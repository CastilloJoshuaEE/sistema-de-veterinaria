using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_AtencionMedica
    {
        private int id;
        private int idCita;
        private int idMascota;
        private int idVeterinario;
        private DateTime fecha;
        private string diagnostico;
        private string tratamiento;
        private string observaciones;

        private CL_InterfaceAtencionMedica obj_atencionMedica = new CL_InterfaceAtencionMedica();
        private CL_InterfaceHistorial obj_historialMedico = new CL_InterfaceHistorial();

        public CL_AtencionMedica() { }

        public CL_AtencionMedica(int id, int idCita, int idMascota, int idVeterinario,
                                 DateTime fecha, string diagnostico, string tratamiento, string observaciones)
        {
            this.id = id;
            this.idCita = idCita;
            this.idMascota = idMascota;
            this.idVeterinario = idVeterinario;
            this.fecha = fecha;
            this.diagnostico = diagnostico;
            this.tratamiento = tratamiento;
            this.observaciones = observaciones;
        }

        public int Id { get => id; set => id = value; }
        public int IdCita { get => idCita; set => idCita = value; }
        public int IdMascota { get => idMascota; set => idMascota = value; }
        public int IdVeterinario { get => idVeterinario; set => idVeterinario = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public string Diagnostico { get => diagnostico; set => diagnostico = value; }
        public string Tratamiento { get => tratamiento; set => tratamiento = value; }
        public string Observaciones { get => observaciones; set => observaciones = value; }

        public int GuardarAtencionMedica()
        {
            return obj_atencionMedica.InsertarAtencionMedica(idCita, idMascota, idVeterinario,
                                                             fecha, diagnostico, tratamiento, observaciones);
        }

        public DataTable ObtenerTodasAtencionesMedicas()
        {
            return obj_atencionMedica.ObtenerTodasAtencionesMedicas();
        }

        public DataTable ObtenerDetallesAtencionMedica(int id)
        {
            return obj_atencionMedica.ObtenerDetallesAtencionMedica(id);
        }

        public bool EliminarAtencionMedica(int idAtencionMedica)
        {
            return obj_atencionMedica.EliminarAtencionMedica(idAtencionMedica);
        }

        public DataTable ObtenerAtencionesPorMascotaYCita(int idMascota, int idCita)
        {
            return obj_atencionMedica.ObtenerAtencionesPorMascotaYCita(idMascota, idCita);
        }

        public int IdVacuna { get; set; }
        public string NombreVacuna { get; set; }
        public string DescripcionVacuna { get; set; }
        public int PeriodoMeses { get; set; }
        public DateTime FechaAplicacionVacuna { get; set; }
        public DateTime FechaProximaVacuna { get; set; }

        // Nuevos métodos para vacunas
        public DataTable ObtenerVacunasDisponibles()
        {
            return obj_atencionMedica.ObtenerVacunasDisponibles();
        }

        public DataTable VerificarVacunaAplicada(int idMascota, string nombreVacuna)
        {
            return obj_atencionMedica.VerificarVacunaAplicada(idMascota, nombreVacuna);
        }

        public int RegistrarVacunaAplicada()
        {
            return obj_atencionMedica.RegistrarVacunaAplicada(
                IdMascota,
                NombreVacuna,
                DescripcionVacuna,
                PeriodoMeses,
                FechaAplicacionVacuna
            );
        }

        public bool ActualizarVacunaAplicada()
        {
            return obj_atencionMedica.ActualizarVacunaAplicada(
                IdVacuna,
                NombreVacuna,
                DescripcionVacuna,
                PeriodoMeses,
                FechaAplicacionVacuna,
                FechaProximaVacuna
            );
        }
    }
}