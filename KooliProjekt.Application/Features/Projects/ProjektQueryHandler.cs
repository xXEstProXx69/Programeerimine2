using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class ProjektQueryHandler
        : IRequestHandler<ProjektQuery, OperationResult<ProjektDto>>
    {
        private readonly IProjektRepository _projektRepository;

        public ProjektQueryHandler(IProjektRepository projektRepository)
        {
            _projektRepository = projektRepository;
        }

        public async Task<OperationResult<ProjektDto>> Handle(
            ProjektQuery request,
            CancellationToken cancellationToken)
        {
            var projekt = await _projektRepository.GetByIdAsync(request.Id);

            if (projekt == null)
            {
                return new OperationResult<ProjektDto>()
                    .AddError("Project not found.");
            }

            var dto = new ProjektDto
            {
                Id = projekt.Id,
                Name = projekt.Name,
                Start = projekt.Start,
                Deadline = projekt.Deadline,
                Budget = projekt.Budget,
                HourlyRate = projekt.HourlyRate,
                Team = projekt.Team
            };

            return new OperationResult<ProjektDto>(dto);
        }
    }
}