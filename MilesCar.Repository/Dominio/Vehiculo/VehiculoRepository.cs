using BaseAPI.Abstraction.DBContext;
using BaseAPI.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MilesCar.Abstraction.DTO.Vehiculo;
using MilesCar.DataAccess;
using MilesCar.Entity.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Repository.Dominio.Vehiculo
{
    public class VehiculoRepository<T> : ARepositoryBase<T> where T : TipoVehiculo
    {
        IDBContext<T> dbctx;
        APIDBContext db;
        public VehiculoRepository(IDBContext<T> _ctx, APIDBContext _db) : base(_ctx, _db)
        {
            this.dbctx = _ctx;
            this.db = _db;
        }

        public async Task<BuscarVehiculosResponseDTO> BuscarVehiculos(BuscarVehiculosRequestDTO req)
        {
            try
            {
                var pickupCountry = await (from l in db.Localidads
                                           where l.IdLocalidad == req.IdLocalidadRecogida
                                           select l.CodigoPais)
                                          .FirstOrDefaultAsync();

                if (string.IsNullOrWhiteSpace(pickupCountry)) {
                    throw new InvalidOperationException("La localidad de recogida no existe o no tiene Código de País.");
                }

                var mercadoData = await (from r in db.ReglaMercados
                                         join m in db.Mercados on r.IdMercado equals m.IdMercado
                                         where r.PaisRecogida == pickupCountry
                                               && r.PaisCliente == req.PaisCliente
                                         select new { m.IdMercado, m.Descripcion })
                                        .FirstOrDefaultAsync();

                if (mercadoData is null)
                {
                    throw new InvalidOperationException("No hay regla de mercado para la combinación de país de recogida y país del cliente.");
                }

                var idMercado = mercadoData.IdMercado;
                var mercadoDesc = mercadoData.Descripcion;

                var sucursalesRecogida = db.Sucursals
                    .Where(s => s.IdLocalidad == req.IdLocalidadRecogida)
                    .Select(s => new { s.IdSucursal, s.Descripcion, s.IdLocalidad });

                var modelosPermitidos = db.ModelosVehiculoMercados
                    .Where(x => x.IdMercado == idMercado)
                    .Select(x => x.IdModelo);

                var candidatos = from v in db.Vehiculos
                                 join s in sucursalesRecogida on v.IdSucursal equals s.IdSucursal
                                 where v.Activo && modelosPermitidos.Contains(v.IdModelo)
                                 select new
                                 {
                                     v.IdVehiculo,
                                     v.Placa,
                                     v.IdModelo,
                                     Modelo = v.IdModeloNavigation.Descripcion,
                                     s.IdSucursal,
                                     Sucursal = s.Descripcion,
                                     s.IdLocalidad
                                 };

                var confirmada = await db.Estados
                    .Where(e => e.Descripcion == "Confirmado")
                    .Select(e => e.IdEstado)
                    .FirstOrDefaultAsync();

                var disponibles = from c in candidatos
                                  where !db.Reservas.Any(r =>
                                      r.IdVehiculo == c.IdVehiculo
                                      && r.IdEstado == confirmada
                                      && req.FechaInicioUtc < r.FechaFin
                                      && req.FechaFinUtc > r.FechaInicio)
                                  select new VehiculoDisponibleDTO(
                                      c.IdVehiculo,
                                      c.Placa,
                                      c.IdModelo,
                                      c.Modelo,
                                      c.IdSucursal,
                                      c.Sucursal,
                                      c.IdLocalidad,
                                      db.Localidads.Where(l => l.IdLocalidad == c.IdLocalidad).Select(l => l.Descripcion).FirstOrDefault(),
                                      mercadoDesc
                                  );

                var lista = await disponibles.AsNoTracking().ToListAsync();

                if (lista.Count == 0)
                {
                    throw new InvalidOperationException("No hay Vehiculos Disponibles, por favor intenta con otras fechas");
                }
                   

                return new BuscarVehiculosResponseDTO(mercadoDesc, lista);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception($"Oops inesperado al buscar vehículos: {ex.Message}", ex);
            }
        }


    }
}
