using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Obter;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorIdadeContem;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNome;
using Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorNomeExato;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.AppService;

public class AppServiceAlunoFb(
    IMediator mediator) : ServiceNotification, IAppServiceAlunoFb
{
    public async Task<CommandResponse<AlunoFbObterResponse>> Obter(AlunoFbObterRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }
    public async Task<CommandResponse<List<AlunoFbListarResponse>>> Listar(AlunoFbListarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public async Task<CommandResponse<AlunoFbAdicionarResponse>> Adicionar(AlunoFbAdicionarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid() 
            ? new CommandResponse<AlunoFbAdicionarResponse>(this) 
            : commandResponse;
    }

    public async Task<CommandResponse<AlunoFbAtualizarResponse>> Atualizar(AlunoFbAtualizarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid() 
            ? new CommandResponse<AlunoFbAtualizarResponse>(this) 
            : commandResponse;
    }

    public async Task<CommandResponse<AlunoFbExcluirResponse>> Excluir(AlunoFbExcluirRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid() 
            ? new CommandResponse<AlunoFbExcluirResponse>(this) 
            : commandResponse;
    }

    public async Task<CommandResponse<List<AlunoFbObterPorNomeResponse>>> ObterPorNome(AlunoFbObterPorNomeRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public async Task<CommandResponse<List<AlunoFbObterPorNomeExatoResponse>>> ObterPorNomeExato(AlunoFbObterPorNomeExatoRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public async Task<CommandResponse<List<AlunoFbObterPorIdadeContemResponse>>> ObterPorIdadeContem(AlunoFbObterPorIdadeContemRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }
}
