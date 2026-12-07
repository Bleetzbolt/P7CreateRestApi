using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Structure;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface ITradeService
    {
        public IEnumerable<Trade> GetAll();

        public UpdateResult Save(Trade trade);

        public St_DTOResult<Trade> Get(int Id);

        public UpdateResult Update(int id, Trade trade);

        public UpdateResult Delete(int id);

    }
}
