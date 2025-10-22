using BaseAPI.Abstraction;
using System;
using System.Collections.Generic;

namespace MilesCar.Entity.Dominio
{
    public partial class Modelo
    {
        public Modelo()
        {
            ModelosVehiculoMercados = new HashSet<ModelosVehiculoMercado>();
            Vehiculos = new HashSet<Vehiculo>();
        }

        public int IdModelo { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<ModelosVehiculoMercado> ModelosVehiculoMercados { get; set; }
        public virtual ICollection<Vehiculo> Vehiculos { get; set; }
    }
}
