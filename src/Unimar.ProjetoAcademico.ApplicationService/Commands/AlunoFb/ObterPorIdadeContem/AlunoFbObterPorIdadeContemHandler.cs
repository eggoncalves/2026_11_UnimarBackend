using NetDevPack.SimpleMediator;
using Mapster;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorIdadeContem
{
    public class AlunoFbObterPorIdadeContemHandler(
        IRepositoryAlunoFb repositoryAlunoFb) : ServiceNotification, IRequestHandler<AlunoFbObterPorIdadeContemRequest, CommandResponse<List<AlunoFbObterPorIdadeContemResponse>>>
    {
        public async Task<CommandResponse<List<AlunoFbObterPorIdadeContemResponse>>> Handle(AlunoFbObterPorIdadeContemRequest request, CancellationToken cancellationToken)
        {
            var alunosFb = await repositoryAlunoFb.ListWhereInAsync(request.Idade01, request.Idade02);
            return new CommandResponse<List<AlunoFbObterPorIdadeContemResponse>>(alunosFb.Adapt<List<AlunoFbObterPorIdadeContemResponse>>(), this);
        }
    }
}
