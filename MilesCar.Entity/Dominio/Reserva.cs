using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Reserva : IEntity
    {
        public int IdReservas { get; set; }
        public int IdVehiculo { get; set; }
        public int IdSucursalRecogida { get; set; }
        public int IdSucursalDevolucion { get; set; }
        public int IdEstado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public virtual Estado IdEstadoNavigation { get; set; } = null!;
        public virtual Sucursal IdSucursalDevolucionNavigation { get; set; } = null!;
        public virtual Sucursal IdSucursalRecogidaNavigation { get; set; } = null!;
    }
}
