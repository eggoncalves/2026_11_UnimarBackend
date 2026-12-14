using FluentValidation;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNomeExato
{
    public class AlunoFbObterPorNomeExatoValidator : AbstractValidator<AlunoFbObterPorNomeExatoRequest>
    {
        public AlunoFbObterPorNomeExatoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do aluno é obrigatório.")
                .MaximumLength(100).WithMessage("O nome do aluno não pode exceder 100 caracteres.");
        }
    }
}
