
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.Public
{
    public class CreateWorkLogCommand : IRequest<OperationResult<WorkLogDto>>
    {
        public int TaskId { get; set; }
        public DateTime Date { get; set; }
        public decimal Hours { get; set; }
        public string Worker { get; set; }
        public string Description { get; set; }
    }
}
