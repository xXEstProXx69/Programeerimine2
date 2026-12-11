using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IBaseRepositoy<T> where T : class
    {
        System.Threading.Tasks.Task<PagedResult<T>> ListAsync(int pageNumber, int pageSize);
        System.Threading.Tasks.Task<T> GetByIdAsync(int id);
        System.Threading.Tasks.Task<T> AddAsync(T entity);
        System.Threading.Tasks.Task UpdateAsync(T entity);
        System.Threading.Tasks.Task DeleteAsync(int id);
    }
}