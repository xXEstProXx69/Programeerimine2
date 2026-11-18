using FluentValidation;

namespace KooliProjekt.Application.Features.Worklog.FileHandling
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        public AddFileCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Work log ID must be greater than 0.");

            RuleFor(x => x.FileName)
                .NotEmpty()
                .WithMessage("File name is required.")
                .Must(name => name == System.IO.Path.GetFileName(name))
                .WithMessage("Invalid file name.");

            RuleFor(x => x.InputStream)
                .NotNull()
                .WithMessage("File content is required.")
                .Must(stream => stream == null || stream.CanRead)
                .WithMessage("File stream must be readable.");
        }
    }
}
