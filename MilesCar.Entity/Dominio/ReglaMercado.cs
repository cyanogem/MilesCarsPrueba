using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class ReglaMercado : IEntity
    {
        public int IdReglaMercado { get; set; }
        public string PaisRecogida { get; set; } = null!;
        public string PaisCliente { get; set; } = null!;
        public int IdMercado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual Mercado IdMercadoNavigation { get; set; } = null!;
    }
}
