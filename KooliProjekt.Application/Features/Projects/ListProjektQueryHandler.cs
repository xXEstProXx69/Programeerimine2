
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Projects
{
    public class ListProjektQueryHandler
        : IRequestHandler<ListProjektQuery, OperationResult<PagedResult<ProjektListDto>>>
    {
        private readonly IProjektRepository _projektRepository;

        public ListProjektQueryHandler(IProjektRepository projektRepository)
        {
            _projektRepository = projektRepository;
        }

        public async Task<OperationResult<PagedResult<ProjektListDto>>> Handle(
            ListProjektQuery request,
            CancellationToken cancellationToken)
        {
            var value = await _projektRepository.ListAsync(
                request.Page,
                request.PageSize);

            var result = new PagedResult<ProjektListDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount,
                Results = value.Results.Select(p => new ProjektListDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Start = p.Start,
                    Deadline = p.Deadline
                }).ToList()
            };

            return new OperationResult<PagedResult<ProjektListDto>>(result);
        }
    }
}
