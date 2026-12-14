using System;
using System.Collections.Generic;
using System.Text;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.AlunoFb.ObterPorIdadeContem
{
    public class AlunoFbObterPorIdadeContemRequest(int idade01, int idade02) : IRequest<CommandResponse<List<AlunoFbObterPorIdadeContemResponse>>>
    {
        public int Idade01 { get; } = idade01;
        public int Idade02 { get; } = idade02;
    }
}
