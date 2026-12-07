using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Structure;
namespace P7CreateRestApi.Services.Interfaces
{
    public interface IRuleNameService
    {
        public IEnumerable<RuleName> GetAll();
        public UpdateResult Save(RuleName ruleName);
        public St_DTOResult<RuleName> Get(int id);
        public UpdateResult Update(int id, RuleName rulename);
        public UpdateResult Delete(int id);
        
    }
}
