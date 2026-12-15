
using core.Specifications;

namespace core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task<List<T>> GetAsync(ISpecification<T> specification);

        Task<T?> GetFirstOrDefaultAsync(ISpecification<T> specification);

        Task<int> CountAsync(ISpecification<T> specification);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task SaveAsync();
    }
}
