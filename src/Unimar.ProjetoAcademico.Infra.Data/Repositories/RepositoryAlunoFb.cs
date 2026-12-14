using Google.Cloud.Firestore;
using Unimar.ProjetoAcademico.Domain.Entities;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;

namespace Unimar.ProjetoAcademico.Infra.Data.Repositories;
public class RepositoryAlunoFb(FirestoreDb firestoreDb) : IRepositoryAlunoFb
{
    private const string Colecao = "Alunos";

    private static AlunoFb Map(DocumentSnapshot d) => new()
    {
        Id = d.Id,
        Nome = d.GetValue<string>("nome"),
        Email = d.GetValue<string>("email"),
        Matricula = d.TryGetValue<string>("matricula", out var matricula) ? matricula : string.Empty,
        Idade = d.GetValue<int>("idade")
    };

    #region Operações de persistência

    public async Task<AlunoFb?> GetByIdAsync(string id)
    {
        var snap = await firestoreDb.Collection(Colecao).Document(id).GetSnapshotAsync();
        return !snap.Exists 
            ? null 
            : Map(snap);
    }

    public async Task<IList<AlunoFb>> ListAsync()
    {
        var snap = await firestoreDb.Collection(Colecao).GetSnapshotAsync();
        return snap.Documents.Select(Map).ToList();
    }

    public async Task<string> AddAsync(AlunoFb aluno)
    {
        var document = new
        {
            nome = aluno.Nome,
            email = aluno.Email,
            matricula = aluno.Matricula,
            idade = aluno.Idade,
            dataCadastro = Timestamp.FromDateTime(DateTime.UtcNow)
        };

        var docRef = await firestoreDb
            .Collection(Colecao)
            .AddAsync(document);

        return docRef.Id;
    }

    public async Task UpdateAsync(string id, AlunoFb aluno)
    {
        var document = new
        {
            nome = aluno.Nome,
            email = aluno.Email,
            matricula = aluno.Matricula,
            idade = aluno.Idade,
            dataCadastro = aluno.DataCadastro
        };

        await firestoreDb.Collection(Colecao)
            .Document(id)
            .SetAsync(document, SetOptions.MergeAll);
    }

    public async Task DeleteAsync(string id)
    {
        await firestoreDb.Collection(Colecao).Document(id).DeleteAsync();
    }

    #endregion

    #region Filtros e Ordenação

    public async Task<IList<AlunoFb>> ListByNomeAsync(string nome) //Implementado
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereGreaterThanOrEqualTo("nome", nome)
            .WhereLessThanOrEqualTo("nome", nome + "\uf8ff");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
        //return [.. snap.Documents.Select(Map)];
    }

    public async Task<IList<AlunoFb>> ListWhereEqualsAsync(string nome) //Implementado
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereEqualTo("nome", nome);

        var snap = await query.GetSnapshotAsync();

        //return snap.Documents.Select(Map).ToList();
        return [.. snap.Documents.Select(Map)];
    }

    public async Task<IList<AlunoFb>> ListWhereNotEqualsAsync(string nome)
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereNotEqualTo("nome", nome);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListWhereGreaterThan_WhereLessThanOrEqualToAsync(int idade01, int idade02)
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereGreaterThan("idade", idade01)
            .WhereLessThanOrEqualTo("idade", idade02);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListWhereInAsync(int idade01, int idade02) //Implementado
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereIn("idade", new object[] { idade01, idade02 });

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListWhereNotInAsync(int idade01, int idade02)
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereNotIn("idade", new object[] { idade01, idade02 });

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    //Where - Array Contains (NÃO VAI FUNCIONAR, POIS EM NOSSO EXEMPLO NÃO TEMOS UM CAMPO DO TIPO ARRAY)
    public async Task<IList<AlunoFb>> ListWhereArrayContainsAsync(string nome01, string nome02)
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereArrayContains("contatos", new object[] { nome01, nome02 });

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    //Where - Array Contains qualquer (OR dentro do array) (NÃO VAI FUNCIONAR, POIS EM NOSSO EXEMPLO NÃO TEMOS UM CAMPO DO TIPO ARRAY)
    public async Task<IList<AlunoFb>> ListWhereArrayContainsAnyAsync(string nome01, string nome02)
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereArrayContainsAny("contatos", new object[] { nome01, nome02 });

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListOrderAsync() //A - Z
    {
        var query = firestoreDb.Collection(Colecao)
            .OrderBy("nome");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListOrderDescAsync() //Z - A
    {
        var query = firestoreDb.Collection(Colecao)
            .OrderByDescending("nome");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListLimitAsync()
    {
        var query = firestoreDb.Collection(Colecao)
            .Limit(5);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    public async Task<IList<AlunoFb>> ListLimitAndOrderAsync()
    {
        var query = firestoreDb.Collection(Colecao)
            .OrderBy("nome")
            .Limit(10);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }

    #endregion
}
