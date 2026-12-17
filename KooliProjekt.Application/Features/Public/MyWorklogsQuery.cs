using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Public
{
    public class MyWorklogsQuery : IRequest<OperationResult<List<WorkLogDto>>>
    {
        public string Worker { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? HoursFrom { get; set; }
        public decimal? HoursTo { get; set; }
    }
}