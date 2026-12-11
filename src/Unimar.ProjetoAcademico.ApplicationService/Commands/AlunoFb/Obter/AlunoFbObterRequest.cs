using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Obter;

public class AlunoFbObterRequest(string id) : IRequest<CommandResponse<AlunoFbObterResponse>>
{
    public string Id { get; } = id;
}
