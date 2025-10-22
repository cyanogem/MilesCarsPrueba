using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Vehiculo : IEntity
    {
        public int IdVehiculo { get; set; }
        public int IdModelo { get; set; }
        public int IdSucursal { get; set; }
        public string Placa { get; set; } = null!;
        public int IdColor { get; set; }
        public int IdTipoVehiculo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual Color IdColorNavigation { get; set; } = null!;
        public virtual Modelo IdModeloNavigation { get; set; } = null!;
        public virtual Sucursal IdSucursalNavigation { get; set; } = null!;
        public virtual TipoVehiculo IdTipoVehiculoNavigation { get; set; } = null!;
    }
}
