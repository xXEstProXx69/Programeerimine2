using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly ICustomerRepository _repository;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(
            ICustomerRepository repository,
            IFileClient fileClient)
        {
            _repository = repository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(
            DeleteFileCommand request,
            CancellationToken cancellationToken)
        {
            var customer = await _repository.GetByIdAsync(request.Id);

            if (customer == null)
                return new OperationResult().AddError("Customer not found.");

            var fileStore = $"{FileStore.Customers}/{request.Id}";

            await _fileClient.Delete(request.FileName, fileStore);

            return new OperationResult();
        }
    }
}