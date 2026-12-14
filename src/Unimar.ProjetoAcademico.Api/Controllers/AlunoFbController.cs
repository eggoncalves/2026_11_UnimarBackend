using Microsoft.AspNetCore.Mvc;
using Unimar.ProjetoAcademico.Api.Controllers.Base;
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

namespace Unimar.ProjetoAcademico.Api.Controllers;

[Route("api/[controller]")] 
[ApiController]
public class AlunoFbController(IAppServiceAlunoFb appServiceAlunoFb) : UnimarControllerBase
{
    [HttpGet("obter")] 
    [ProducesResponseType(typeof(CommandResponse<AlunoFbObterResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Obter([FromQuery] string id)
    {
        var commandResponse = await appServiceAlunoFb.Obter(new AlunoFbObterRequest(id));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("obter-por-nome")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<AlunoFbObterPorNomeResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorNome([FromQuery] string nome)
    {
        var commandResponse = await appServiceAlunoFb.ObterPorNome(new AlunoFbObterPorNomeRequest(nome));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("obter-por-nome-exato")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<AlunoFbObterPorNomeExatoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorNomeExato([FromQuery] string nome)
    {
        var commandResponse = await appServiceAlunoFb.ObterPorNomeExato(new AlunoFbObterPorNomeExatoRequest(nome));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("obter-por-idade-contem")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<AlunoFbObterPorIdadeContemResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorIdadeContem([FromQuery] int idade01, [FromQuery] int idade02)
    {
        var commandResponse = await appServiceAlunoFb.ObterPorIdadeContem(new AlunoFbObterPorIdadeContemRequest(idade01, idade02));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("listar")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<AlunoFbListarResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var commandResponse = await appServiceAlunoFb.Listar(new AlunoFbListarRequest());
        return RespostaCustomizada(commandResponse);
    }

    [HttpPost("adicionar")]
    [ProducesResponseType(typeof(CommandResponse<AlunoFbAdicionarResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Adicionar(AlunoFbAdicionarRequest request)
    {
        var commandResponse = await appServiceAlunoFb.Adicionar(request);
        return RespostaCustomizada(commandResponse);
    }

    [HttpPut("atualizar")]
    [ProducesResponseType(typeof(CommandResponse<AlunoFbAtualizarResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Atualizar(AlunoFbAtualizarRequest request)
    {
        var commandResponse = await appServiceAlunoFb.Atualizar(request);
        return RespostaCustomizada(commandResponse);
    }

    [HttpDelete("excluir")]
    [ProducesResponseType(typeof(CommandResponse<AlunoFbExcluirResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Excluir([FromQuery] string id)
    {
        var commandResponse = await appServiceAlunoFb.Excluir(new AlunoFbExcluirRequest(id));
        return RespostaCustomizada(commandResponse);
    }
}
