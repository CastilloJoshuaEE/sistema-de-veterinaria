using CapaDatos.Interface;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace CapaNegocio
{
    public class CL_Veterinario : CL_Persona
    {
        private readonly CL_InterfaceVeterinario obj_veterinario = new CL_InterfaceVeterinario();
        private decimal _pagoMensual;
        private EspecialidadVeterinaria _especialidad;

        // Constructor sin parámetros
        public CL_Veterinario() : base(0, string.Empty, string.Empty, string.Empty, string.Empty) { }

        public CL_Veterinario(int id, string nombre, string apellido, string telefono, string correo)
            : base(id, nombre, apellido, telefono, correo) { }

        public override bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return false;

            return Regex.IsMatch(telefono, @"^[0-9]{7,15}$");
        }

        public decimal PagoMensual
        {
            get => _pagoMensual;
            set => _pagoMensual = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(value), "El pago mensual no puede ser negativo");
        }

        public EspecialidadVeterinaria Especialidad
        {
            get => _especialidad;
            set => _especialidad = value;
        }

        // Métodos de la clase
        public string ObtenerDescripcionEspecialidad()
        {
            var fieldInfo = _especialidad.GetType().GetField(_especialidad.ToString());
            var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : _especialidad.ToString();
        }

        public DataTable ObtenerTodasEspecialidades()
        {
            var dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Nombre", typeof(string));

            var especialidades = Enum.GetValues(typeof(EspecialidadVeterinaria))
                                   .Cast<EspecialidadVeterinaria>();

            int i = 1;
            foreach (var esp in especialidades)
            {
                dt.Rows.Add(i, ObtenerDescripcionEspecialidad(esp));
                i++;
            }

            return dt;
        }

        // Resto de métodos...
        public DataTable ObtenerVeterinarios() => obj_veterinario.ObtenerVeterinarios();

        public DataTable ObtenerVeterinarioPorCedula(string cedula) => obj_veterinario.ObtenerVeterinarioPorCedula(cedula);

        public static string ObtenerDescripcionEspecialidad(EspecialidadVeterinaria especialidad)
        {
            var fieldInfo = especialidad.GetType().GetField(especialidad.ToString());
            var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : especialidad.ToString();
        }

        public bool RegistrarVeterinario(string cedula, string nombre, string apellido, string telefono,
                                        int idEspecialidad, decimal pagoMensual,
                                        string direccion = null, string correo = null)
        {
            if (!ValidarTelefono(telefono))
                throw new ArgumentException("Teléfono no válido");

            return obj_veterinario.InsertarVeterinario(cedula, nombre, apellido, telefono,
                                                     idEspecialidad, pagoMensual, direccion, correo);
        }

        // Resto de métodos...
        public bool ActualizarVeterinario(int idVeterinario, string cedula, string nombre, string apellido,
                                         string telefono, int idEspecialidad, decimal pagoMensual,
                                         string direccion = null, string correo = null)
        {
            if (!ValidarTelefono(telefono))
                throw new ArgumentException("Teléfono no válido");

            return obj_veterinario.ActualizarVeterinario(idVeterinario, cedula, nombre, apellido,
                                                       telefono, idEspecialidad, pagoMensual,
                                                       direccion, correo);
        }



        public bool EliminarVeterinario(int idVeterinario) => obj_veterinario.EliminarVeterinario(idVeterinario);

        public DataTable ObtenerVeterinarioPorId(int idVeterinario) => obj_veterinario.ObtenerVeterinarioPorId(idVeterinario);

        public DataTable ObtenerVeterinariosPorNombre(string nombre) => obj_veterinario.ObtenerVeterinariosPorNombre(nombre);

        public DataTable ObtenerVeterinariosPorEspecialidad(string especialidad)
            => obj_veterinario.ObtenerVeterinariosPorEspecialidad(especialidad);
        public DataTable ObtenerVeterinariosPorServicio(int idServicio)
        {
            return obj_veterinario.ObtenerVeterinariosPorServicio(idServicio);
        }
    }
}