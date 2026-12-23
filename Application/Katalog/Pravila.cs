using FluentValidation;

namespace Application;

public class Pravila : AbstractValidator<Djelo>
{
    public static readonly string[] Nivoi = ["Početni", "Srednji", "Napredni"];
    public Pravila()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(160).WithMessage("Naziv ima najviše 160 znakova.");
        RuleFor(x => x.Opis).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Aranzmani).NotEmpty().WithMessage("Potreban je najmanje jedan aranžman.");
        RuleForEach(x => x.Aranzmani).NotNull().ChildRules(v =>
        {
            v.RuleFor(x => x.NazivVerzije).NotEmpty().MaximumLength(100);
            v.RuleFor(x => x.NivoTezine).Must(n => Nivoi.Contains(n)).WithMessage("Nepoznat nivo.");
            v.RuleFor(x => x.PutanjaDoNota).MaximumLength(120)
                .Matches(@"\A[\p{L}0-9 _-]+\.[pP][dD][fF]\z").WithMessage("Unesite ime PDF datoteke iz foldera Note.");
        });
    }
}
