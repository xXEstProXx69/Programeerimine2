using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class SaveCustomerCommandHandler
        : IRequestHandler<SaveCustomerCommand, OperationResult>
    {
        private readonly ICustomerRepository _customerRepository;

        public SaveCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<OperationResult> Handle(
            SaveCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var user = await _customerRepository.GetByIdAsync(request.UserId);

            if (user == null)
            {
                return result.AddPropertyError(
                    "UserId",
                    "Cannot find user with ID " + request.UserId);
            }

            var customer = new Customer();

            if (request.Id == 0)
            {
                customer.Id = request.UserId;
            }
            else
            {
                customer = await _customerRepository.GetByIdAsync(request.Id);

                if (customer == null)
                {
                    return result.AddPropertyError(
                        "Id",
                        "Cannot find customer with ID " + request.Id);
                }
            }

            customer.CustomerName = request.Title;

            if (request.Id == 0)
            {
                await _customerRepository.AddAsync(customer);
            }
            else
            {
                await _customerRepository.UpdateAsync(customer);
            }

            return result;
        }
    }
}