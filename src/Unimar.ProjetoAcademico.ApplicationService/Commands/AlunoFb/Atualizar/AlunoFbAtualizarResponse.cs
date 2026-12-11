namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.Atualizar;

public class AlunoFbAtualizarResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
