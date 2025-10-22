using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class ModelosVehiculoMercado : IEntity
    {
        public int IdModeloVehiculoMercado { get; set; }
        public int IdModelo { get; set; }
        public int IdMercado { get; set; }

        public virtual Mercado IdMercadoNavigation { get; set; } = null!;
        public virtual Modelo IdModeloNavigation { get; set; } = null!;
    }
}
