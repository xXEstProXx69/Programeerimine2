using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProjectsQuery : IRequest<OperationResult<List<ProjektDto>>>
    {
    }
}