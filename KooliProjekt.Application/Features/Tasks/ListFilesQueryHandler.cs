using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tasks
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<List<string>>>
    {
        private readonly ITaskRepository _repository;
        private readonly IFileClient _fileClient;

        public ListFilesQueryHandler(ITaskRepository repository, IFileClient fileClient)
        {
            _repository = repository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<List<string>>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                return new OperationResult<List<string>>().AddError("Task not found.");

            var fileStore = $"{FileStore.Tasks}/{request.Id}";
            var files = await _fileClient.List(fileStore);

            return new OperationResult<List<string>>(new List<string>(files));
        }
    }
}