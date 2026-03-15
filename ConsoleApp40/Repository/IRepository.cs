namespace ConsoleApp40.Repository
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();
        T? GetById(Guid id);
        void Create(T entity);
        void Update(T entity);
        void Delete(Guid id);
    }
}