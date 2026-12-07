using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Structure;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IBidService
    {
        public IEnumerable<Bid> GetAll();
        public St_DTOResult<Bid> Get(int id);
        public UpdateResult Save(Bid bid);
        public UpdateResult Update(int id, Bid bid);
        public UpdateResult Delete(int id);

    }
}
