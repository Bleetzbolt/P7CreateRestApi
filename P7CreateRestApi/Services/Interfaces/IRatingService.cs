using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Structure;


namespace P7CreateRestApi.Services.Interfaces
{
    public interface IRatingService
    {
        public IEnumerable<Rating> GetAll();
        public St_DTOResult<Rating> Get(int id);
        public UpdateResult Save(Rating rating);
        public UpdateResult Update(int id, Rating rating);
        public UpdateResult Delete(int id);



    }
}
