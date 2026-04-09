using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_Medicamento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string Dosis { get; set; }
        public string Frecuencia { get; set; }
        public string Duracion { get; set; }

        private IMedicamento obj_medicamento = new CL_InterfaceMedicamento();

        public DataTable ObtenerMedicamentosDisponibles()
        {
            return obj_medicamento.ObtenerMedicamentosDisponibles();
        }

        public CL_Medicamento ObtenerMedicamentoPorId(int idMedicamento)
        {
            var medicamento = obj_medicamento.ObtenerMedicamentoPorId(idMedicamento);
            if (medicamento != null)
            {
                this.Id = medicamento.Id;
                this.Nombre = medicamento.Nombre;
                this.Descripcion = medicamento.Descripcion;
                this.Precio = medicamento.Precio;
            }
            return this;
        }
        public bool GuardarMedicamentoRecetado(int idAtencionMedica, int idMedicamento, string dosis, string frecuencia, string duracion)
        {
            return obj_medicamento.InsertarMedicamentoRecetado(idAtencionMedica, idMedicamento, dosis, frecuencia, duracion);
        }
        public DataTable ObtenerMedicamentosPorAtencion(int idAtencionMedica)
        {
            return obj_medicamento.ObtenerMedicamentosPorAtencion(idAtencionMedica);
        }

    }
}