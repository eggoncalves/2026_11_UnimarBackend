using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNomeExato;
public class AlunoFbObterPorNomeExatoRequest(string nome) : IRequest<CommandResponse<List<AlunoFbObterPorNomeExatoResponse>>>
{
    public string Nome { get; } = nome;
}
