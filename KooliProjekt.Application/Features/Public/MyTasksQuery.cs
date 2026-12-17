using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Public
{
    public class MyTasksQuery : IRequest<OperationResult<List<TaskDto>>>
    {
        public string Title { get; set; }
        public string Worker { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
        public bool? IsCompleted { get; set; }
    }
}