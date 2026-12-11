using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class SaveProjektCommandHandler : IRequestHandler<SaveProjektCommand, OperationResult>
    {
        private readonly IProjektRepository _projektRepository;
        private readonly ICustomerRepository _customerRepository;

        public SaveProjektCommandHandler(
            IProjektRepository projektRepository,
            ICustomerRepository customerRepository)
        {
            _projektRepository = projektRepository;
            _customerRepository = customerRepository;
        }

        public async Task<OperationResult> Handle(SaveProjektCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var customer = await _customerRepository.GetByIdAsync(request.UserId);

            if (customer == null)
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);

            Projekt projekt;

            if (request.Id == 0)
            {
                projekt = new Projekt();
            }
            else
            {
                projekt = await _projektRepository.GetByIdAsync(request.Id);

                if (projekt == null)
                    return result.AddPropertyError("Id", "Cannot find project with ID " + request.Id);
            }

            projekt.Name = request.Title;
            projekt.CustomerId = request.UserId;

            if (request.Id == 0)
                await _projektRepository.AddAsync(projekt);
            else
                await _projektRepository.UpdateAsync(projekt);

            return result;
        }
    }
}