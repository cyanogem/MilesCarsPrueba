using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Localidad : IEntity
    {
        public Localidad()
        {
            Sucursals = new HashSet<Sucursal>();
        }

        public int IdLocalidad { get; set; }
        public string Descripcion { get; set; } = null!;
        public int IdCiudad { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public string? CodigoPais { get; set; }

        public virtual Ciudad IdCiudadNavigation { get; set; } = null!;
        public virtual ICollection<Sucursal> Sucursals { get; set; }
    }
}
