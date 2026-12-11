using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Excluir;

public class AlunoFbExcluirRequest(string id) : IRequest<CommandResponse<AlunoFbExcluirResponse>>
{
    public string Id { get; } = id;
}
