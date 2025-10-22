using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Abstraction.DTO.Vehiculo
{
    public record VehiculoDisponibleDTO(
        int IdVehiculo,
        string Placa,
        int IdModelo,
        string Modelo,
        int IdSucursal,
        string Sucursal,
        int IdLocalidad,
        string Localidad,
        string Mercado
    );
}
