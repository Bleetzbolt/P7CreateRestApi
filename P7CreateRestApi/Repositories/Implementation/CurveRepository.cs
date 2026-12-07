using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class CurveRepository : ICurveRepository
    {
        private readonly LocalDbContext _context;

        public CurveRepository(LocalDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CurvePoint> GetAll()
        {
            return _context.CurvePoints.ToList();
        }

        public CurvePoint? Get(int id)
        {
            return _context.CurvePoints.Find(id);

        }

        public int Save(CurvePoint curvePoint)
        {
            _context.CurvePoints.Add(curvePoint);
            return _context.SaveChanges();
        }

        public int Update(CurvePoint curvePoint)
        {
            _context.CurvePoints.Update(curvePoint);
            return _context.SaveChanges();
        }

        public int Delete(CurvePoint curvePoint)
        {
                _context.CurvePoints.Remove(curvePoint);
                return _context.SaveChanges();
        }

    }
}
