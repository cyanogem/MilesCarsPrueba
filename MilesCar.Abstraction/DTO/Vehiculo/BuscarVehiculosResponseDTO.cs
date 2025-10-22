using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Abstraction.DTO.Vehiculo
{
    public record BuscarVehiculosResponseDTO(
        string Mercado,
        List<VehiculoDisponibleDTO> Vehiculos
    );
}
