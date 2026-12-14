using FluentValidation;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorIdadeContem
{
    public class AlunoFbObterPorIdadeContemValidator : AbstractValidator<AlunoFbObterPorIdadeContemRequest>
    {
        public AlunoFbObterPorIdadeContemValidator()
        {
            RuleFor(x => x.Idade01).GreaterThan(0).WithMessage("Idade01 deve ser maior que 0.");
            RuleFor(x => x.Idade02).GreaterThan(0).WithMessage("Idade02 deve ser maior que 0.");
        }
    }
}
