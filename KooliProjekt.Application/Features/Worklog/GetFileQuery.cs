using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.IO;

namespace KooliProjekt.Application.Features.Worklog.FileHandling
{
    public class GetFileQuery : IRequest<OperationResult<FileResult>>
    {
        public int Id { get; set; }
        public string FileName { get; set; }
    }

    public class FileResult
    {
        public string FileName { get; set; }
        public Stream Content { get; set; }
    }
}
