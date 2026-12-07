using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class BidRepository : IBidRepository
    {
        private readonly LocalDbContext _context;

        public BidRepository(LocalDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Bid> GetAll()
        {
            return _context.Bids.ToList();
        }


        public int Save(Bid bid)
        {
            _context.Bids.Add(bid);
            return _context.SaveChanges();
        }
       
        public Bid? Get(int id)
        {
           return _context.Bids.Find(id);
        }

        public int Update(Bid bid)
        {
                _context.Bids.Update(bid);
                return _context.SaveChanges();  
        }

        public int Delete(Bid bid)
        {
               _context.Bids.Remove(bid);
               return _context.SaveChanges();
            
        }
        
    }
}
