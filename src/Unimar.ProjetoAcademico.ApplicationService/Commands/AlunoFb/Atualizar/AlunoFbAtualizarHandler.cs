using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Atualizar;

public class AlunoFbAtualizarHandler(
    IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbAtualizarRequest, CommandResponse<AlunoFbAtualizarResponse>>
{
    public async Task<CommandResponse<AlunoFbAtualizarResponse>> Handle(AlunoFbAtualizarRequest request, CancellationToken cancellationToken)
    {
        var alunoFb = await repositoryAlunoFb.GetByIdAsync(request.Id.ToString());
        if (alunoFb is null)
        {
            AddNotification("AlunoAtualizarHandler", "Aluno não encontrado.");
            return new CommandResponse<AlunoFbAtualizarResponse>(this);
        }

        request.Adapt(alunoFb);

        await repositoryAlunoFb.UpdateAsync(alunoFb.Id, alunoFb);

        return new CommandResponse<AlunoFbAtualizarResponse>(new AlunoFbAtualizarResponse(alunoFb.Id, "Aluno atualizado com sucesso!"), this);
    }
}
