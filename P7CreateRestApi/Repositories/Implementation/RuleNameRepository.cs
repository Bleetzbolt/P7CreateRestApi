using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class RuleNameRepository : IRuleNameRepository
    {
        private readonly LocalDbContext _context;

        public RuleNameRepository(LocalDbContext context)
        {
            _context = context;
        }

        public IEnumerable<RuleName> GetAll()
        {
            return _context.RuleNames.ToList();

        }

        public int Save(RuleName rulename)
        {
            _context.RuleNames.Add(rulename);

            return _context.SaveChanges();
        }

        public RuleName? Get(int id)
        {
            return _context.RuleNames.Find(id); ;
        }



        public int Update(RuleName ruleName)
        {
            _context.Update(ruleName);
            return _context.SaveChanges();
        }

        public int Delete(RuleName rulename)
        {
            _context.RuleNames.Remove(rulename);
            return _context.SaveChanges();
        }

    }
}
