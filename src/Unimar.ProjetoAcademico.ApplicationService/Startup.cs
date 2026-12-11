using Microsoft.Extensions.DependencyInjection;
using Unimar.ProjetoAcademico.ApplicationService.Mapping;

namespace Unimar.ProjetoAcademico.ApplicationService
{
    public static class Startup
    {
        public static void InitApplicationService(this IServiceCollection services)
        {
            MapsterConfiguration.Register();
            Console.WriteLine("Iniciando Unimar Projeto Acadêmico Application Service...");
        }
    }
}
