using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Ciudad : IEntity
    {
        public Ciudad()
        {
            Localidads = new HashSet<Localidad>();
        }

        public int IdCiudad { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<Localidad> Localidads { get; set; }
    }
}
