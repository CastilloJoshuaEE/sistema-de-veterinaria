using CapaDatos.Interface;
using CapaDatos.SQL;
using System;
using System.ComponentModel;
using System.Data;

namespace CapaNegocio
{
    public enum EspecialidadVeterinaria
    {
        [Description("Medicina General")]
        MedicinaGeneral,
        [Description("Cirugía Veterinaria")]
        Cirugia,
        [Description("Dermatología")]
        Dermatologia,
        [Description("Cardiología")]
        Cardiologia,
        [Description("Odontología")]
        Odontologia,
        [Description("Oftalmología")]
        Oftalmologia,
        [Description("Neurología")]
        Neurologia,
        [Description("Urgencias")]
        Urgencias,
        [Description("Nutrición")]
        Nutricion,
        [Description("Vacunación y Desparasitación")]
        VacunacionDesparasitacion
    }
}