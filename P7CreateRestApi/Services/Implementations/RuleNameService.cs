using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Data;

namespace P7CreateRestApi.Services.Implementations
{
    public class RuleNameService : IRuleNameService
    {
        public readonly IRuleNameRepository _ruleNameRepository;

        public RuleNameService(IRuleNameRepository ruleNameRepository)
        {
            _ruleNameRepository = ruleNameRepository;
        }

        public IEnumerable<RuleName> GetAll()
        {
            return _ruleNameRepository.GetAll();
        }

        public UpdateResult Save(RuleName ruleName)
        {
            switch (_ruleNameRepository.Save(ruleName))
            {
                case >0:
                    return UpdateResult.Success;
                case 0:
                default:
                    return UpdateResult.Error;
            }
                        
        }
        public St_DTOResult<RuleName> Get(int id)
        {
            St_DTOResult<RuleName> ruleNameResult = new()
            {
                DTO = _ruleNameRepository.Get(id)
            };

            switch (ruleNameResult.DTO)
            {
                case null:
                    ruleNameResult.UpdateResult = UpdateResult.NotFound;
                    break;
                default:
                    ruleNameResult.UpdateResult = UpdateResult.Success;
                    break;
            }

            return ruleNameResult;
        }
        public UpdateResult Update(int id, RuleName rulename)
        {
            var ExistingBid = _ruleNameRepository.Get(id);
            if (ExistingBid != null)
            {
                rulename.Id = id;
                if (_ruleNameRepository.Update(rulename) > 0)
                {
                    return UpdateResult.Success;
                }

                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }
        public UpdateResult Delete(int id)
        {
            var rulename = _ruleNameRepository.Get(id);
            if (rulename != null)
            {
                if (_ruleNameRepository.Delete(rulename) > 0)
                    return UpdateResult.Success;
                return UpdateResult.Error;
            }
            return UpdateResult.NotFound;
        }









    }
}
