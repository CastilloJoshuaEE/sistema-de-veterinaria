using System;

namespace CapaNegocio
{
    public abstract class CL_Persona
    {
        protected int _id;
        protected string _nombre;
        protected string _apellido;
        protected string _telefono;
        protected string _correo;

        protected CL_Persona(int id, string nombre, string apellido, string telefono, string correo)
        {
            this._id = id;
            this._nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
            this._apellido = apellido ?? throw new ArgumentNullException(nameof(apellido));
            this._telefono = telefono ?? throw new ArgumentNullException(nameof(telefono));
            this._correo = correo ?? throw new ArgumentNullException(nameof(correo));
        }

        // Propiedades con implementación explícita
        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public string Nombre
        {
            get => _nombre;
            set => _nombre = value ?? throw new ArgumentNullException(nameof(value));
        }

        public string Apellido
        {
            get => _apellido;
            set => _apellido = value ?? throw new ArgumentNullException(nameof(value));
        }

        public string Telefono
        {
            get => _telefono;
            set => _telefono = value ?? throw new ArgumentNullException(nameof(value));
        }

        public string Correo
        {
            get => _correo;
            set => _correo = value ?? throw new ArgumentNullException(nameof(value));
        }

        public abstract bool ValidarTelefono(string telefono);
    }
}