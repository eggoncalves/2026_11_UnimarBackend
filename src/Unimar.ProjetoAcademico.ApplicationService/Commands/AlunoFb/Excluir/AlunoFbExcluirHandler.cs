using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Excluir;

public class AlunoFbExcluirHandler(
    IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbExcluirRequest, CommandResponse<AlunoFbExcluirResponse>>
{
    public async Task<CommandResponse<AlunoFbExcluirResponse>> Handle(AlunoFbExcluirRequest request,
        CancellationToken cancellationToken)
    {
        var alunoFb = await repositoryAlunoFb.GetByIdAsync(request.Id);
        if (alunoFb is null)
        {
            AddNotification("AlunoExcluirHandler", "Aluno não encontrado.");
            return new CommandResponse<AlunoFbExcluirResponse>(this);
        }

        await repositoryAlunoFb.DeleteAsync(alunoFb.Id);

        return new CommandResponse<AlunoFbExcluirResponse>(new AlunoFbExcluirResponse(alunoFb.Id, "Aluno excluído com sucesso!"), this);
    }
}
