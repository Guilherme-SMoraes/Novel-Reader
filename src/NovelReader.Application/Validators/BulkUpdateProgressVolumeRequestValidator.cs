using FluentValidation;
using NovelReader.Application.DTOs.Progress;

namespace NovelReader.Application.Validators
{
    public class BulkUpdateProgressVolumeRequestValidator : AbstractValidator<BulkUpdateProgressVolumeRequest>
    {
        public BulkUpdateProgressVolumeRequestValidator()
        {
            RuleFor(x => x.WorkType)
                .IsInEnum().WithMessage("Tipo de formato inválido.");

            RuleFor(x => x.StartChapter)
                .GreaterThan(0).WithMessage("O capítulo inicial deve ser maior que zero.");

            RuleFor(x => x.EndChapter)
                .GreaterThan(0).WithMessage("O capítulo final deve ser maior que zero.")
                .GreaterThanOrEqualTo(x => x.StartChapter)
                .WithMessage("O capítulo final deve ser maior ou igual ao capítulo inicial.");

            RuleFor(x => x.Volume)
                .GreaterThan(0).WithMessage("O volume deve ser maior que zero.")
                .When(x => x.Volume.HasValue);
        }
    }
}
