using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tasks
{
    public class ListTaskQuery : IRequest<OperationResult<PagedResult<TaskListDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Title { get; set; }
        public string Worker { get; set; }
        public int? ProjektId { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
        public decimal? EstimatedHoursFrom { get; set; }
        public decimal? EstimatedHoursTo { get; set; }
        public bool? IsCompleted { get; set; }
        public bool? IsWithoutProject { get; set; }
    }
}