using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Listar;

public class AlunoFbListarHandler(
    IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbListarRequest, CommandResponse<List<AlunoFbListarResponse>>>
{
    public async Task<CommandResponse<List<AlunoFbListarResponse>>> Handle(AlunoFbListarRequest request, CancellationToken cancellationToken)
    {
        var alunosFb = await repositoryAlunoFb.ListAsync();
        return new CommandResponse<List<AlunoFbListarResponse>>(alunosFb.Adapt<List<AlunoFbListarResponse>>(), this);
    }
}
