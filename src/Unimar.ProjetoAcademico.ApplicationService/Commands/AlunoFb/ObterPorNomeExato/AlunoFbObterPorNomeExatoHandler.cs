using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNomeExato
{
    public class AlunoFbObterPorNomeExatoHandler(
        IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbObterPorNomeExatoRequest, CommandResponse<List<AlunoFbObterPorNomeExatoResponse>>>
    {
        public async Task<CommandResponse<List<AlunoFbObterPorNomeExatoResponse>>> Handle(AlunoFbObterPorNomeExatoRequest request, CancellationToken cancellationToken)
        {
            var alunosFb = await repositoryAlunoFb.ListWhereEqualsAsync(request.Nome);
            return new CommandResponse<List<AlunoFbObterPorNomeExatoResponse>>(alunosFb.Adapt<List<AlunoFbObterPorNomeExatoResponse>>(), this);
        }
    }
}
