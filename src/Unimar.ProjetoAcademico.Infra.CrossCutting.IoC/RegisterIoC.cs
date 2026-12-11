using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Unimar.ProjetoAcademico.ApplicationService.AppService;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.UoW;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.Data.Context;
using Unimar.ProjetoAcademico.Infra.Data.Firebase;
using Unimar.ProjetoAcademico.Infra.Data.Repositories;
using Unimar.ProjetoAcademico.Infra.Data.UoW;

namespace Unimar.ProjetoAcademico.Infra.CrossCutting.IoC
{
    public static class RegisterIoC
    {
        public static IServiceCollection AddIoC(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            #region Application Services

            services.AddScoped<IAppServiceCurso, AppServiceCurso>();
            services.AddScoped<IAppServiceAlunoFb, AppServiceAlunoFb>();

            #endregion

            #region Repositories

            services.AddScoped<IRepositoryCurso, RepositoryCurso>();
            services.AddScoped<IRepositoryAluno, RepositoryAluno>();

            services.AddScoped<IRepositoryAlunoFb, RepositoryAlunoFb>();

            #endregion

            #region Unit of Work

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            #endregion

            #region Context    

            services.AddDbContext<ProjetoAcademicoContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("UnimarProjetoAcademicoConnection"));
            });

            #endregion

            #region Firebase

            // 1. Lê as configurações do appsettings (ou User Secrets / variáveis de ambiente)
            var firebaseOptions = new FirebaseOptions
            {
                ApiKey = configuration["Firebase:ApiKey"] ?? string.Empty,
                ProjectId = configuration["Firebase:ProjectId"] ?? string.Empty,
                ServiceAccountPath = configuration["Firebase:ServiceAccountPath"] ?? string.Empty
            };

            // 2. Registra UMA instância de FirestoreDb para toda a aplicação
            services.AddSingleton(provider =>
            {
                // 3. Lê o JSON da Service Account e cria a credencial do Google
                var googleCredential =
                    CredentialFactory
                        .FromFile<ServiceAccountCredential>(firebaseOptions.ServiceAccountPath)
                        .ToGoogleCredential();

                // 4. Monta o cliente do Firestore apontando para o projeto certo
                var db = new FirestoreDbBuilder
                {
                    ProjectId = firebaseOptions.ProjectId,
                    Credential = googleCredential
                }.Build();

                return db;
            });

            #endregion

            return services;
        }
    }
}
