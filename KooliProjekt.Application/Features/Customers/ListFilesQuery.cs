using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Customers
{
    public class ListFilesQuery : IRequest<OperationResult<List<string>>>
    {
        public int Id { get; set; }
    }
}
