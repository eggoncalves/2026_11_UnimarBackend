using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Obter;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorIdadeContem;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNome;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNomeExato;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification.Interface;

namespace Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services
{
    public interface IAppServiceAlunoFb : IServiceNotification
    {
        Task<CommandResponse<AlunoFbObterResponse>> Obter(AlunoFbObterRequest request);
        Task<CommandResponse<List<AlunoFbListarResponse>>> Listar(AlunoFbListarRequest request);
        Task<CommandResponse<AlunoFbAdicionarResponse>> Adicionar(AlunoFbAdicionarRequest request);
        Task<CommandResponse<AlunoFbAtualizarResponse>> Atualizar(AlunoFbAtualizarRequest request);
        Task<CommandResponse<AlunoFbExcluirResponse>> Excluir(AlunoFbExcluirRequest request);
        Task<CommandResponse<List<AlunoFbObterPorNomeResponse>>> ObterPorNome(AlunoFbObterPorNomeRequest request);
        Task<CommandResponse<List<AlunoFbObterPorNomeExatoResponse>>> ObterPorNomeExato(AlunoFbObterPorNomeExatoRequest request);
        Task<CommandResponse<List<AlunoFbObterPorIdadeContemResponse>>> ObterPorIdadeContem(AlunoFbObterPorIdadeContemRequest request);
    }
}
