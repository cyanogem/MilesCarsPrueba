using Microsoft.AspNetCore.Mvc;
using MilesCar.Abstraction.DTO;
using MilesCar.Abstraction.DTO.Vehiculo;
using MilesCar.BAL.Dominio.Vehiculo;
using MilesCar.Entity.Dominio;

namespace MilesCar.Rest.Controllers
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class VehiculoController : Controller
    {
        VehiculoBAL<TipoVehiculo> _logicaBAL;

        public VehiculoController(VehiculoBAL<TipoVehiculo> _logicaBAL)
        {
            this._logicaBAL = _logicaBAL;
        }

        #region Vehiculos 
        [HttpPost]
        public async Task<ActionResult<ResponseServicesDTO>> BuscarVehiculos(BuscarVehiculosRequestDTO parametros)
        {
            var response = await _logicaBAL.BuscarVehiculos(parametros);
            return response.Success ? Ok(response) : BadRequest(response);

        }
        #endregion
    }
}
