using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories.Interface
{
    public interface ICurveRepository
    {
        public IEnumerable<CurvePoint> GetAll();

        public CurvePoint? Get(int id);

        public int Save(CurvePoint curvePoint);

        public int Update(CurvePoint curvePoint);

        public int Delete(CurvePoint curvePoint);

    }
}
