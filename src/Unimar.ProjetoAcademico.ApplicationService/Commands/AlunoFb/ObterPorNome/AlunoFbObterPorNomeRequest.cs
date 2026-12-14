using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNome;
public class AlunoFbObterPorNomeRequest(string nome) : IRequest<CommandResponse<List<AlunoFbObterPorNomeResponse>>>
{
    public string Nome { get; } = nome;
}
