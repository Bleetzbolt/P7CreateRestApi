using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class TradeRepository : ITradeRepository
    {
        private readonly LocalDbContext _context;

        public TradeRepository(LocalDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Trade> GetAll()
        {
            return _context.Trades.ToList();

        }

        public int Save(Trade trade)
        {
            _context.Trades.Add(trade);
            return _context.SaveChanges();
        }

        public Trade? Get(int id)
        {
            return _context.Trades.Find(id);
        }

        public int Update(Trade trade)
        {
            _context.Update(trade);
            return _context.SaveChanges();
        }

        public int Delete(Trade trade)
        {
            _context.Trades.Remove(trade);
            return _context.SaveChanges();
        }
    }
}
