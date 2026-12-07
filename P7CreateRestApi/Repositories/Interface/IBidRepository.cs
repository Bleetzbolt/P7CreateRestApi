using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories.Interface
{
    public interface IBidRepository
    {
        IEnumerable<Bid> GetAll();

        int Save(Bid bid);

        Bid? Get(int id);

        int Update(Bid bid);

        int Delete(Bid bid);
    }
}
