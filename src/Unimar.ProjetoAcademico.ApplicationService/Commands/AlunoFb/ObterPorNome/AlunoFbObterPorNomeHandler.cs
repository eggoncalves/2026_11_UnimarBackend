using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNome
{
    public class AlunoFbObterPorNomeHandler(
        IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbObterPorNomeRequest, CommandResponse<List<AlunoFbObterPorNomeResponse>>>
    {
        public async Task<CommandResponse<List<AlunoFbObterPorNomeResponse>>> Handle(AlunoFbObterPorNomeRequest request, CancellationToken cancellationToken)
        {
            var alunosFb = await repositoryAlunoFb.ListByNomeAsync(request.Nome);
            return new CommandResponse<List<AlunoFbObterPorNomeResponse>>(alunosFb.Adapt<List<AlunoFbObterPorNomeResponse>>(), this);
        }
    }
}
