using FluentValidation;

namespace KooliProjekt.Application.Features.Tasks.FileHandling
{
    public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
    {
        public DeleteFileCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Task ID must be greater than 0.");

            RuleFor(x => x.FileName)
                .NotEmpty()
                .WithMessage("File name is required.")
                .Must(name => name == System.IO.Path.GetFileName(name))
                .WithMessage("Invalid file name.");
        }
    }
}
