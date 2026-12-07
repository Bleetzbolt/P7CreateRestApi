using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories.Interface
{
    public interface IRuleNameRepository
    {
        public IEnumerable<RuleName> GetAll();
        public int Save(RuleName rulename);
        public RuleName? Get(int id);
        public int Update(RuleName ruleName);
        public int Delete(RuleName rulename);
    }
}
