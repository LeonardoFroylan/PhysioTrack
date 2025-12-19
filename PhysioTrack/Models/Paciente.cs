using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhysioTrack.Models
{
    //Estructura de la tabla pacientes en la base de datos Supabase
    [Table("pacientes")]
    public class Paciente : BaseModel
    {
        //En la estructura de la tabla el signo ? indica que el campo puede ser nulo

        [PrimaryKey("id", false)] // ID Auomatico sin neesidad que se lo proporcione el usuario
        public int Id { get; set; }

        [Column("nombre_completo")] //definicion de la columna nombre_completo
        public string? NombreCompleto { get; set; } 

        [Column("diagnostico")] // definicion de la columna diagnostico
        public string? Diagnostico { get; set; }

        [Column("telefono")] // definicion de la columna telefono
        public string? Telefono { get; set; }

        [Column("created_at")] // definicion de la columna created_at se genera automaticamente
        public DateTime FechaIngreso { get; set; }

        [Column("esta_dado_alta")] // definicion de la columna esta_dado_alta
        public bool EstaDadoAlta { get; set; }

        [Column("tratamiento_actual")] // definicion de la columna tratamiento_actual
        public string? TratamientoActual { get; set; } 

        [Column("proxima_cita")] // definicion de la columna proxima_cita
        public DateTime? ProximaCita { get; set; }

        [Column("fecha_alta")] // definicion de la columna fecha_alta
        public DateTime? FechaAlta { get; set; }
    }
}
