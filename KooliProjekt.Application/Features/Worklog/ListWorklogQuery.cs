using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Worklog
{
    public class ListWorklogQuery : IRequest<OperationResult<PagedResult<WorkLogListDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Worker { get; set; }
        public int? TaskId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? HoursFrom { get; set; }
        public decimal? HoursTo { get; set; }
        public bool? IsDescriptionEmpty { get; set; }
    }
}