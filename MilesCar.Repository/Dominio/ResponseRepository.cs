using Microsoft.Extensions.Logging;
using BaseAPI.Abstraction.DBContext;
using BaseAPI.Repository;
using MilesCar.Entity.Dominio.Base;
using MilesCar.DataAccess;

namespace Base.Repository.Dominio
{ 
    public class ResponseRepository<T> : ARepositoryBase<T> where T : Response
    {
        IDBContext<T> dbctx;
        APIDBContext db;

        public ResponseRepository(IDBContext<T> _ctx, APIDBContext _db) : base(_ctx, _db)
        {
            this.dbctx = _ctx;
            this.db = _db;

        }

        public T Save(T entity)
        {
            return this.dbctx.Save(entity);
        }
        public Response? GetByCodigoRespuesta(int code, int language)
        {
            return this.dbctx.GetAll().Where(x => x.ResponseCode.Equals(code)).Where(x => x.IdIdioma.Equals(language)).Take(1).FirstOrDefault();
        }
    }
}
