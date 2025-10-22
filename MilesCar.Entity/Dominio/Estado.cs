using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Estado : IEntity
    {
        public Estado()
        {
            Reservas = new HashSet<Reserva>();
        }

        public int IdEstado { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<Reserva> Reservas { get; set; }
    }
}
