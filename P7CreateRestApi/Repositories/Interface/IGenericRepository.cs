namespace P7CreateRestApi.Repositories.Interface
{
    public interface IGenericRepository
    {
        public IEnumerable<T> GetAll<T>() where T : class;
        public int Save<T>(T entity) where T : class;
        public T? Get<T>(int id) where T : class;
        public int Update<T>(T entity) where T : class;
        public int Delete<T>(T entity) where T : class;

        public object? GetPrimaryKey<T>(T entity) where T : class;

        


    }
}
