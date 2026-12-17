using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers
{
    public class ListCustomerQueryHandler
        : IRequestHandler<ListCustomerQuery, OperationResult<PagedResult<CustomerListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCustomerQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CustomerListDto>>> Handle(
            ListCustomerQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CustomerListDto>>();
            result.Value = PagedResult<CustomerListDto>.Empty(request.PageSize);

            if (request.Page <= 0 || request.PageSize <= 0 || request.Id <= 0)
                return result;

            var query = _dbContext.Customers.AsNoTracking().AsQueryable();

            if (request.Id.HasValue)
                query = query.Where(c => c.Id == request.Id.Value);

            if (!string.IsNullOrWhiteSpace(request.CustomerName))
            {
                var name = request.CustomerName.Trim();
                query = query.Where(c => c.CustomerName.Contains(name));
            }

            var page = await query.OrderBy(c => c.CustomerName)
                .Select(c => new CustomerListDto
                {
                    Id = c.Id,
                    CustomerName = c.CustomerName
                })
                .GetPagedAsync(request.Page, request.PageSize);

            result.Value = page;
            return result;
        }
    }
}