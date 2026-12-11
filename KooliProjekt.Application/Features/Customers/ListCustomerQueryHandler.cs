using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class ListCustomerQueryHandler
        : IRequestHandler<ListCustomerQuery, OperationResult<PagedResult<CustomerListDto>>>
    {
        private readonly ICustomerRepository _customerRepository;

        public ListCustomerQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<OperationResult<PagedResult<CustomerListDto>>> Handle(
            ListCustomerQuery request,
            CancellationToken cancellationToken)
        {
            var value = await _customerRepository.ListAsync(
                request.Page,
                request.PageSize);

            var result = new PagedResult<CustomerListDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount,
                Results = value.Results.Select(c => new CustomerListDto
                {
                    Id = c.Id,
                    CustomerName = c.CustomerName
                }).ToList()
            };

            return new OperationResult<PagedResult<CustomerListDto>>(result);
        }
    }
}