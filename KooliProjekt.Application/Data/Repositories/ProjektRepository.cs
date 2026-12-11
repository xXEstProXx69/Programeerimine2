using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class ProjektRepository
        : BaseRepository<Projekt>, IProjektRepository
    {
        public ProjektRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public override async Task<PagedResult<Projekt>> ListAsync(
            int pageNumber, int pageSize)
        {
            return await DbContext.Projekts
                .Include(p => p.Customer)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}