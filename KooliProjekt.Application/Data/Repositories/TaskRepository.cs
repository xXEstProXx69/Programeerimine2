using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TaskRepository
        : BaseRepository<KooliProjekt.Application.Data.Task>, ITaskRepository
    {
        public TaskRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public override async Task<PagedResult<KooliProjekt.Application.Data.Task>>
            ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Tasks
                .Include(t => t.Projekt)
                .ThenInclude(p => p.Customer)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}