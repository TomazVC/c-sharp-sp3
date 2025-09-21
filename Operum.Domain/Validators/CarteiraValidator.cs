using FluentValidation;
using Operum.Domain.Entities;

namespace Operum.Domain.Validators;

public class CarteiraValidator : AbstractValidator<Carteira>
{
    public CarteiraValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome da carteira é obrigatório")
            .Length(3, 100).WithMessage("Nome deve ter entre 3 e 100 caracteres");

        RuleFor(x => x.ClienteId)
            .NotEmpty().WithMessage("ClienteId é obrigatório");

        RuleFor(x => x.Itens)
            .NotEmpty().WithMessage("Carteira deve ter pelo menos um item")
            .Must(HaveValidWeights).WithMessage("A soma dos pesos deve ser igual a 100%");
    }

    private static bool HaveValidWeights(ICollection<ItemCarteira> itens)
    {
        if (!itens.Any()) return false;
        
        var somaPercentuais = itens.Sum(i => i.PesoPercentual);
        return Math.Abs(somaPercentuais - 100) < 0.01m; // Tolerância para arredondamentos
    }
}

public class ItemCarteiraValidator : AbstractValidator<ItemCarteira>
{
    public ItemCarteiraValidator()
    {
        RuleFor(x => x.CarteiraId)
            .NotEmpty().WithMessage("CarteiraId é obrigatório");

        RuleFor(x => x.AtivoId)
            .NotEmpty().WithMessage("AtivoId é obrigatório");

        RuleFor(x => x.PesoPercentual)
            .GreaterThan(0).WithMessage("Peso percentual deve ser maior que zero")
            .LessThanOrEqualTo(100).WithMessage("Peso percentual deve ser menor ou igual a 100");
    }
}
