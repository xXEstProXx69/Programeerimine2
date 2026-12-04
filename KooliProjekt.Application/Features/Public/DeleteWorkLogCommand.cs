
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteWorkLogCommand : IRequest<OperationResult>
    {
        public int Id { get; set; }
    }
}
