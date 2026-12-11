using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Obter;

public class AlunoFbObterHandler(
    IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbObterRequest, CommandResponse<AlunoFbObterResponse>>
{
    public async Task<CommandResponse<AlunoFbObterResponse>> Handle(AlunoFbObterRequest request, CancellationToken cancellationToken)
    {
        var alunoFb = await repositoryAlunoFb.GetByIdAsync(request.Id);
        if (alunoFb is null)
        {
            AddNotification("AlunoObterHandler", "Aluno não encontrado.");
            return new CommandResponse<AlunoFbObterResponse>(this);
        }

        return new CommandResponse<AlunoFbObterResponse>(alunoFb.Adapt<AlunoFbObterResponse>(), this);
    }
}
