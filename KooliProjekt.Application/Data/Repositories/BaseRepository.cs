
using System;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepositoy<T>
        where T : class
    {
        public ApplicationDbContext DbContext { get; private set; }

        public BaseRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public virtual async System.Threading.Tasks.Task<T> AddAsync(T entity)
        {
            await DbContext.AddAsync(entity);
            await DbContext.SaveChangesAsync();
            return entity;
        }

        public virtual async System.Threading.Tasks.Task DeleteAsync(int id)
        {
            var entity = await DbContext.FindAsync<T>(id);

            if (entity != null)
            {
                DbContext.Remove(entity);
                await DbContext.SaveChangesAsync();
            }
        }

        public virtual async System.Threading.Tasks.Task<T> GetByIdAsync(int id)
        {
            return await DbContext.FindAsync<T>(id);
        }

        public virtual async System.Threading.Tasks.Task<PagedResult<T>> ListAsync(
            int pageNumber, int pageSize)
        {
            return await DbContext.Set<T>()
                .GetPagedAsync(pageNumber, pageSize);
        }

        public virtual async System.Threading.Tasks.Task UpdateAsync(T entity)
        {
            DbContext.Update(entity);
            await DbContext.SaveChangesAsync();
        }
    }
}
