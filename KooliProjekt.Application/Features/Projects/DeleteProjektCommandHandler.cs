using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class DeleteProjektCommandHandler : IRequestHandler<DeleteProjektCommand, OperationResult>
    {
        private readonly IProjektRepository _repository;

        public DeleteProjektCommandHandler(IProjektRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DeleteProjektCommand request, CancellationToken cancellationToken)
        {
            await _repository.DeleteAsync(request.Id);
            return new OperationResult();
        }
    }
}