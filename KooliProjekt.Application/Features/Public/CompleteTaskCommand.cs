using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CompleteTaskCommand : IRequest<OperationResult<TaskDto>>
    {
        public int Id { get; set; }
    }
}