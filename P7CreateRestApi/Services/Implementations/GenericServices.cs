using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using P7CreateRestApi.Repositories.Interface;

namespace P7CreateRestApi.Services.Implementations
{
    public class GenericServices: IGenericServices
    {
        public readonly IGenericRepository _genericRepository;

        public GenericServices(IGenericRepository genericRepository)
        {
            _genericRepository = genericRepository;
        }


        public IEnumerable<T> GetAll<T>() where T : class
        {
            return _genericRepository.GetAll<T>();
        }

        public St_DTOResult<T> Get<T>(int id) where T:class
        {
            St_DTOResult<T> EntityResult = new()
            {
                DTO = _genericRepository.Get<T>(id)
            };

            switch (EntityResult.DTO)
            {
                case null:
                    EntityResult.UpdateResult = UpdateResult.NotFound;
                    break;
                default:
                    EntityResult.UpdateResult = UpdateResult.Success;
                    break;
            }

            return EntityResult;
        }

        public UpdateResult Save<T>(T entity) where T : class
        {
            switch (_genericRepository.Save(entity))
            {

                case > 0:
                    return UpdateResult.Success;

                default:
                    return UpdateResult.Error;
            }
        }

        public UpdateResult Update<T>(int id, T entity) where T : class, IEntity
        {
            var ExistingEntity = _genericRepository.Get<T>(id);
         
            if (ExistingEntity != null)
            {
               
                entity.Id = id;
                if (_genericRepository.Update(entity) > 0)
                {
                    return UpdateResult.Success;
                }
                
                
            }
            return UpdateResult.NotFound;
        }

        public UpdateResult Delete<T>(int id) where T : class
        {
            var entity  = _genericRepository.Get<T>(id);
            if (entity != null)
            {
                if (_genericRepository.Delete<T>(entity) > 0)
                    return UpdateResult.Success;
                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }




    }
}
