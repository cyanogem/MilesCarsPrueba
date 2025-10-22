using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Color : IEntity
    {
        public Color()
        {
            Vehiculos = new HashSet<Vehiculo>();
        }

        public int IdColor { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<Vehiculo> Vehiculos { get; set; }
    }
}
