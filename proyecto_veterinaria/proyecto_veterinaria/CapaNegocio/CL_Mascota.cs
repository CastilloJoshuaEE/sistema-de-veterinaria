using System;
using System.Data;
using CapaDatos.Interface;

namespace CapaNegocio
{
    public class CL_Mascota
    {
        private int id;
        private int idCliente;
        private string nombre;
        private string especie;
        private string raza;
        private char sexo;
        private DateTime? fechaNacimiento;
        private decimal? peso;
        private string color;
        private byte[] fotoBytes;

        private IMascota obj_mascota = new CL_InterfaceMascota();

        public CL_Mascota()
        {
        }

        public CL_Mascota(int id, int idCliente, string nombre, string especie, string raza, char sexo, DateTime? fechaNacimiento, decimal? peso, string color, byte[] fotoBytes)
         {
            this.id = id;
            this.idCliente = idCliente;
            this.nombre = nombre;
            this.especie = especie;
            this.raza = raza;
            this.sexo = sexo;
            this.fechaNacimiento = fechaNacimiento;
            this.peso = peso;
            this.color = color;
            this.fotoBytes = fotoBytes;
        }

        // Propiedades públicas
        public int Id { get => id; set => id = value; }
        public int IdCliente { get => idCliente; set => idCliente = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Especie { get => especie; set => especie = value; }
        public string Raza { get => raza; set => raza = value; }
        public char Sexo { get => sexo; set => sexo = value; }
        public DateTime? FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public decimal? Peso { get => peso; set => peso = value; }
        public string Color { get => color; set => color = value; }
        public byte[] FotoBytes { get => fotoBytes; set => fotoBytes = value; }

        public DataTable ObtenerMascotasPorCliente(int idCliente)
        {
            return obj_mascota.ObtenerMascotasPorCliente(idCliente);
        }

        // Nuevo método agregado
        public DataTable ObtenerMascotaPorId(int idMascota)
        {
            return obj_mascota.ObtenerMascotaPorId(idMascota);
        }

        public DataTable ObtenerFichaMedica(int idMascota)
        {
            return obj_mascota.ObtenerFichaMedica(idMascota);
        }

        public int InsertarMascota()
        {
            return obj_mascota.InsertarMascota(idCliente, nombre, especie, raza, sexo, fechaNacimiento, peso, color, fotoBytes);
        }

        public bool ActualizarMascota()
        {
            return obj_mascota.ActualizarMascota(id, idCliente, nombre, especie, raza, sexo, fechaNacimiento, peso, color, fotoBytes);
        }

        public bool EliminarMascota()
        {
            return obj_mascota.EliminarMascota(id);
        }
        public byte[] ObtenerFotoMascota(int idMascota)
        {
            this.id = idMascota;
            return obj_mascota.ObtenerFotoMascota(idMascota);
        }
        public bool ActualizarFichaMedica(int idMascota, string alergias, string enfermedadesCronicas, string observaciones)
        {
            this.id = idMascota;
            return obj_mascota.ActualizarFichaMedica(idMascota, alergias, enfermedadesCronicas, observaciones);
        }
    }
}