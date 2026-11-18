using FluentValidation;

namespace KooliProjekt.Application.Features.Worklog.FileHandling
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Work log ID must be greater than 0.");
        }
    }
}
