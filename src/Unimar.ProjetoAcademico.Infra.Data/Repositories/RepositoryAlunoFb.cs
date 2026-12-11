using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;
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

    public Task<IList<AlunoFb>> ListByNomeAsync(string nome)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereEqualsAsync(string nome)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereNotEqualsAsync(string nome)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereGreaterThan_WhereLessThanOrEqualToAsync(int idade01, int idade02)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereInAsync(int idade01, int idade02)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereNotInAsync(int idade01, int idade02)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereArrayContainsAsync(string nome01, string nome02)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListWhereArrayContainsAnyAsync(string nome01, string nome02)
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListOrderAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListOrderDescAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListLimitAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IList<AlunoFb>> ListLimitAndOrderAsync()
    {
        throw new NotImplementedException();
    }
}
