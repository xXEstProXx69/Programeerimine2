using FluentValidation;

namespace KooliProjekt.Application.Features.Tasks.FileHandling
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Task ID must be greater than 0.");
        }
    }
}
