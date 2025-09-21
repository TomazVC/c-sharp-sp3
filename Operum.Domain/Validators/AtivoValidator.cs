using FluentValidation;
using Operum.Domain.Entities;

namespace Operum.Domain.Validators;

public class AtivoValidator : AbstractValidator<Ativo>
{
    public AtivoValidator()
    {
        RuleFor(x => x.Ticker)
            .NotEmpty().WithMessage("Ticker é obrigatório")
            .Length(3, 20).WithMessage("Ticker deve ter entre 3 e 20 caracteres");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .Length(5, 200).WithMessage("Nome deve ter entre 5 e 200 caracteres");

        RuleFor(x => x.Classe)
            .IsInEnum().WithMessage("Classe deve ser válida");

        RuleFor(x => x.Risco)
            .InclusiveBetween(0, 100).WithMessage("Risco deve estar entre 0 e 100");

        RuleFor(x => x.LiquidezDias)
            .GreaterThanOrEqualTo(0).WithMessage("Liquidez em dias deve ser maior ou igual a zero");

        RuleFor(x => x.IndiceReferencia)
            .NotEmpty().WithMessage("Índice de referência é obrigatório")
            .Length(2, 50).WithMessage("Índice de referência deve ter entre 2 e 50 caracteres");
    }
}
