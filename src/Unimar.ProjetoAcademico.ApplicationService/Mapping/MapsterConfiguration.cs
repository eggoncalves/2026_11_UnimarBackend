using Mapster;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Curso.Listar;
using Unimar.ProjetoAcademico.Domain.Entities;

namespace Unimar.ProjetoAcademico.ApplicationService.Mapping;

public static class MapsterConfiguration
{
    private static readonly TimeZoneInfo SaoPauloTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static void Register()
    {
        TypeAdapterConfig.GlobalSettings
            .NewConfig<Curso, CursoListarResponse>()
            .Map(destination => destination.DataCadastro,
                source => ConvertToSaoPauloTime(source.DataCadastro));
    }

    private static DateTimeOffset? ConvertToSaoPauloTime(DateTime? dateTime)
    {
        if (dateTime is null)
            return null;

        // Utc já indica UTC; Local indica o fuso da máquina e é convertido;
        // Unspecified não informa o fuso e, neste fluxo, é considerado UTC.
        var utcDateTime = dateTime.Value.Kind switch
        {
            DateTimeKind.Utc => dateTime.Value,
            DateTimeKind.Local => dateTime.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc)
        };

        return TimeZoneInfo.ConvertTime(
            new DateTimeOffset(utcDateTime),
            SaoPauloTimeZone);
    }
}
