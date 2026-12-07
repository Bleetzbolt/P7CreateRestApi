using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;
using System.Security.Cryptography;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class RatingRepository : IRatingRepository
    {
        private readonly LocalDbContext _context;

        public RatingRepository(LocalDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Rating> GetAll()
        {
            return _context.Ratings.ToList();
        }

        public int Save(Rating rating)
        {
            _context.Ratings.Add(rating);
            return _context.SaveChanges();
        }

        public Rating? Get(int id)
        {
            return _context.Ratings.Find(id);
        }
        
        public int Update(Rating rating)
        {
            _context.Ratings.Update(rating);
            return _context.SaveChanges();

        }

        public int Delete(Rating rating)
        {
            _context.Ratings.Remove(rating);
            return _context.SaveChanges();
        }

    }
}
