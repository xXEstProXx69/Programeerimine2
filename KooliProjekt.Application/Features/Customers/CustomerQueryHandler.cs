using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class CustomerQueryHandler
        : IRequestHandler<CustomerQuery, OperationResult<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<OperationResult<CustomerDto>> Handle(
            CustomerQuery request,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id);

            if (customer == null)
            {
                return new OperationResult<CustomerDto>()
                    .AddError("Customer not found.");
            }

            var dto = new CustomerDto
            {
                Id = customer.Id,
                CustomerName = customer.CustomerName
            };

            return new OperationResult<CustomerDto>(dto);
        }
    }
}