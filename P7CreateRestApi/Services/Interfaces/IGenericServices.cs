using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Structure;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IGenericServices
    {
        public IEnumerable<T> GetAll<T>() where T : class;
        public St_DTOResult<T> Get<T>(int id) where T:class ;
        public UpdateResult Save<T>(T entity) where T :class;
        public UpdateResult Update<T>(int id,T entity) where T:class,IEntity;
        public UpdateResult Delete<T>(int id) where T :class;


    }
}
