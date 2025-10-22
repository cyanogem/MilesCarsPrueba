using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio    
{
    public partial class Mercado : IEntity
    {
        public Mercado()
        {
            ModelosVehiculoMercados = new HashSet<ModelosVehiculoMercado>();
            ReglaMercados = new HashSet<ReglaMercado>();
        }

        public int IdMercado { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<ModelosVehiculoMercado> ModelosVehiculoMercados { get; set; }
        public virtual ICollection<ReglaMercado> ReglaMercados { get; set; }
    }
}
