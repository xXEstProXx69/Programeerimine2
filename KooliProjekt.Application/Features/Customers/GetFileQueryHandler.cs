using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class GetFileQueryHandler : IRequestHandler<GetFileQuery, OperationResult<FileResult>>
    {
        private readonly ICustomerRepository _repository;
        private readonly IFileClient _fileClient;

        public GetFileQueryHandler(ICustomerRepository repository, IFileClient fileClient)
        {
            _repository = repository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<FileResult>> Handle(GetFileQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                return new OperationResult<FileResult>().AddError("Customer not found.");

            var fileStore = $"{FileStore.Customers}/{request.Id}";

            try
            {
                var stream = await _fileClient.Get(request.FileName, fileStore);

                return new OperationResult<FileResult>(
                    new FileResult
                    {
                        FileName = request.FileName,
                        Content = stream
                    });
            }
            catch (System.IO.FileNotFoundException)
            {
                return new OperationResult<FileResult>().AddError("File not found.");
            }
        }
    }
}