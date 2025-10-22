using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Abstraction.DTO.Vehiculo
{
    public record BuscarVehiculosRequestDTO(
        int IdLocalidadRecogida,
        int IdLocalidadDevolucion,
        string PaisCliente,
        DateTime FechaInicioUtc,
        DateTime FechaFinUtc
    );
}
