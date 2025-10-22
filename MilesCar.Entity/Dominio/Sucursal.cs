using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Sucursal : IEntity
    {
        public Sucursal()
        {
            ReservaIdSucursalDevolucionNavigations = new HashSet<Reserva>();
            ReservaIdSucursalRecogidaNavigations = new HashSet<Reserva>();
            Vehiculos = new HashSet<Vehiculo>();
        }

        public int IdSucursal { get; set; }
        public int IdLocalidad { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual Localidad IdLocalidadNavigation { get; set; } = null!;
        public virtual ICollection<Reserva> ReservaIdSucursalDevolucionNavigations { get; set; }
        public virtual ICollection<Reserva> ReservaIdSucursalRecogidaNavigations { get; set; }
        public virtual ICollection<Vehiculo> Vehiculos { get; set; }
    }
}
