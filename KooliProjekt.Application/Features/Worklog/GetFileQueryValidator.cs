using FluentValidation;

namespace KooliProjekt.Application.Features.Worklog.FileHandling
{
    public class GetFileQueryValidator : AbstractValidator<GetFileQuery>
    {
        public GetFileQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Work log ID must be greater than 0.");

            RuleFor(x => x.FileName)
                .NotEmpty()
                .WithMessage("File name is required.")
                .Must(name => name == System.IO.Path.GetFileName(name))
                .WithMessage("Invalid file name.");
        }
    }
}
