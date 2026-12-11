using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult>
    {
        private readonly IProjektRepository _repository;
        private readonly IFileClient _fileClient;

        public AddFileCommandHandler(IProjektRepository repository, IFileClient fileClient)
        {
            _repository = repository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                return new OperationResult().AddError("Project not found.");

            var fileStore = $"{FileStore.Projects}/{request.Id}";
            await _fileClient.Save(request.FileName, fileStore, request.InputStream);

            return new OperationResult();
        }
    }
}