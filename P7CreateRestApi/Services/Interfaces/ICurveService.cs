using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Structure;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface ICurveService
    {
        public IEnumerable<CurvePoint> GetAll();
        public St_DTOResult<CurvePoint> Get(int id);
        public UpdateResult Save(CurvePoint curvePoint);
        public UpdateResult Update(int id, CurvePoint curvePoint);
        public UpdateResult Delete(int id);

    }
}
