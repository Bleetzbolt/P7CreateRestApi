using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories.Interface
{
    public interface ITradeRepository
    {
        public IEnumerable<Trade> GetAll();
        public int Save(Trade trade);
        public Trade? Get(int id);
        public int Update(Trade trade);
        public int Delete(Trade trade);
    }
}
