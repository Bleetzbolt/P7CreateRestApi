using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class GenericRepository : IGenericRepository
    {
        private readonly LocalDbContext _context;

        public GenericRepository(LocalDbContext context)
        {
            _context = context;
        }
        public IEnumerable<T> GetAll<T>() where T : class
        {
            return _context.Set<T>().ToList();
        }

        public int Save<T>(T entity) where T : class
        {            
            _context.Add(entity);
            return _context.SaveChanges();
        }

        public T? Get<T>(int id) where T : class
        {
            return _context.Set<T>().Find(id);
        }

        public int Update<T>(T entity) where T : class
        {
           
           _context.Set<T>().Update(entity);
            return _context.SaveChanges();
        }

        public int Delete<T>(T entity) where T : class
        {
            _context.Set<T>().Remove(entity);
            return _context.SaveChanges();

        }
       

        public object? GetPrimaryKey<T>(T entity) where T : class
        {
            var entityType = _context.Model.FindEntityType(typeof(T));

            var primaryKey = entityType?.FindPrimaryKey();

            if (primaryKey == null)
                return null;

            var property = primaryKey.Properties.First();

            return _context.Entry(entity).Property(property.Name).CurrentValue;
        }

    }
}
