using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories.Interface
{
    public interface IRatingRepository
    {
        public IEnumerable<Rating> GetAll();
        public int Save(Rating rating);
        public Rating? Get(int id);
        public int Update(Rating rating);
        public int Delete(Rating rating);

    }
}
