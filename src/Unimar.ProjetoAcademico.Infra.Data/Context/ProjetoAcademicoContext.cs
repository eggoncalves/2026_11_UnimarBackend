using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Unimar.ProjetoAcademico.Domain.Entities;
using Unimar.ProjetoAcademico.Domain.Entities.Base;
using Unimar.ProjetoAcademico.Infra.CrossCutting.NotificationPattern.DTOs;

namespace Unimar.ProjetoAcademico.Infra.Data.Context
{
    public class ProjetoAcademicoContext(
        DbContextOptions<ProjetoAcademicoContext> options) 
        : DbContext(options)
    {
        public DbSet<Curso> CursoSet { get; set; }
        public DbSet<Aluno> AlunoSet { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Enum>().HaveConversion<string>();
            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<Notification>();

            //1 a 1
            //modelBuilder.ApplyConfiguration(new CursoConfiguration());
            //modelBuilder.ApplyConfiguration(new AlunoConfiguration());

            //Todos
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            AtualizarAuditoria();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AtualizarAuditoria()
        {
            var agora = DateTime.Now.ToUniversalTime();

            foreach (var entry in ChangeTracker.Entries<EntityBase>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.DataCadastro = agora;
                        //entry.CurrentValues
                        //entry.OriginalValues
                        break;

                        /*
                         *
                         * 1 - Eduardo - SI (OriginalValues)
                         * 1 - Eduardo - ADM (CurrentValues)
                         *
                         * Curso mudou de SI para ADM
                         *
                         */


                    //case EntityState.Modified:
                    //    entry.Entity.DataModificacao = agora;
                    //    break;
                }
            }
        }
    }
}
