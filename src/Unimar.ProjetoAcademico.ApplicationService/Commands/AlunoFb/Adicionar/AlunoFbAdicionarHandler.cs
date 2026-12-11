using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Adicionar;

public class AlunoFbAdicionarHandler(
    IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbAdicionarRequest, CommandResponse<AlunoFbAdicionarResponse>>
{
    public async Task<CommandResponse<AlunoFbAdicionarResponse>> Handle(AlunoFbAdicionarRequest request, CancellationToken cancellationToken)
    {
        var alunoFb = request.Adapt<Domain.Entities.AlunoFb>();

        var id = await repositoryAlunoFb.AddAsync(alunoFb);

        return new CommandResponse<AlunoFbAdicionarResponse>(new AlunoFbAdicionarResponse(id, "Aluno adicionado com sucesso!"), this);
    }
}
