using BaseAPI.BAL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MilesCar.Abstraction.DTO;
using MilesCar.Abstraction.DTO.Vehiculo;
using MilesCar.Entity.Dominio;
using MilesCar.Repository.Dominio.Vehiculo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.BAL.Dominio.Vehiculo
{
    public class VehiculoBAL<T> : ABussinesBase<T> where T : TipoVehiculo
    {
        VehiculoRepository<T> VehiculoRepository;
        private readonly IConfiguration _configuration;

        public VehiculoBAL(
        VehiculoRepository<T> _repositorio,
        IConfiguration configuration)
        {
            this.VehiculoRepository = _repositorio;
            this._configuration = configuration;
        }

        public override ResponseServicesDTO DeleteById(int id, int language)
        {
            throw new NotImplementedException();
        }

        public override ResponseServicesDTO GetAll(int language)
        {
            throw new NotImplementedException();
        }

        public override ResponseServicesDTO GetAllByPage(int _page, int _countByPage, int language)
        {
            throw new NotImplementedException();
        }

        public override ResponseServicesDTO GetById(int id, int language)
        {
            throw new NotImplementedException();
        }

        public override ResponseServicesDTO Save(T entity, int language)
        {
            throw new NotImplementedException();
        }

        public override ResponseServicesDTO Update(T entity, int language)
        {
            throw new NotImplementedException();
        }

        #region Vehiculos

        public async Task<ResponseServicesDTO> BuscarVehiculos(BuscarVehiculosRequestDTO parametros)
        {
            return await EjecutarOperacionAsync(() => VehiculoRepository.BuscarVehiculos(parametros));
        }

        #endregion

        #region EjecutarOperacion 
        private async Task<ResponseServicesDTO> EjecutarOperacionAsync<TResult>(Func<Task<TResult>> operacion)
        {
            try
            {
                var resultado = await operacion();
                return new ResponseServicesDTO
                {
                    ObjectResponse = resultado,
                    Success = resultado is bool boolResult ? boolResult : resultado != null
                };
            }
            catch (InvalidOperationException ex)
            {
                return new ResponseServicesDTO
                {
                    Success = false,
                    ErrorDetails = new ErrorDetails { ErrorMessage = ex.Message }
                };
            }
            catch (ArgumentException ex)
            {
                return new ResponseServicesDTO
                {
                    Success = false,
                    ErrorDetails = new ErrorDetails { ErrorMessage = ex.Message }
                };
            }
            catch (Exception ex)
            {
                return new ResponseServicesDTO
                {
                    Success = false,
                    ErrorDetails = new ErrorDetails { ErrorMessage = ex.Message }
                };
            }
        }

        #endregion
    }
}
