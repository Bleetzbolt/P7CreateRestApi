using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Security.Cryptography;

namespace P7CreateRestApi.Services.Implementations
{
        public class CurveService : ICurveService
    {
    
        public readonly ICurveRepository _curveRepository;

        public CurveService(ICurveRepository curveRepository)
        {
            _curveRepository = curveRepository;
        }


        public IEnumerable<CurvePoint> GetAll()
        {
            return _curveRepository.GetAll();
        }

        public St_DTOResult<CurvePoint> Get(int id)
        {
            St_DTOResult<CurvePoint> curveResult = new()
            {
                DTO = _curveRepository.Get(id)
            };

            switch (curveResult.DTO)
            {
                case null:
                    curveResult.UpdateResult = UpdateResult.NotFound;
                    break;
                default:
                    curveResult.UpdateResult = UpdateResult.Success;
                    break;
            }

            return curveResult;
        }



        public UpdateResult Save(CurvePoint curvePoint)
        {
            switch (_curveRepository.Save(curvePoint))
            {

                case > 0:
                    return UpdateResult.Success;

                default:
                    return UpdateResult.Error;
            }
        }

        public UpdateResult Update(int id, CurvePoint curvePoint)
        {
            var ExistingCurve = _curveRepository.Get(id);
            if (ExistingCurve != null)
            {
                curvePoint.Id = id;
                if (_curveRepository.Update(curvePoint) > 0)
                {
                    return UpdateResult.Success;
                }

                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }

        public UpdateResult Delete(int id)
        {
            var curvePoint = _curveRepository.Get(id);
            if (curvePoint != null)
            {
                if (_curveRepository.Delete(curvePoint) > 0)
                    return UpdateResult.Success;
                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }   
    }
}
