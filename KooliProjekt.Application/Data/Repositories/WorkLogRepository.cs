using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;    

namespace KooliProjekt.Application.Data.Repositories
{
    public class WorkLogRepository
        : BaseRepository<WorkLog>, IWorkLogRepository
    {
        public WorkLogRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public override async Task<PagedResult<WorkLog>> ListAsync(
            int pageNumber, int pageSize)
        {
            return await DbContext.WorkLogs
                .Include(w => w.Task)
                    .ThenInclude(t => t.Projekt)
                        .ThenInclude(p => p.Customer)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}