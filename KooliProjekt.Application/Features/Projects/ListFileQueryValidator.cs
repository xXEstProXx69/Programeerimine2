using FluentValidation;

namespace KooliProjekt.Application.Features.Projects.Files
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Project ID must be greater than 0.");
        }
    }
}