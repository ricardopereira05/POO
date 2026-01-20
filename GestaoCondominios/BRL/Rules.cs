/*
 *  <copyright file="Rules.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Camada de regras de negócio responsável por validar operações antes de aceder à camada de dados.</description>
 *  <date>14/12/2025</date>
 */

using GestaoCondominiosLib.BO; 
using GestaoCondominiosLib.DL; 
using GestaoCondominiosLib.Exceptions; 

namespace GestaoCondominiosLib.BRL
{
    /// <summary>
    /// Classe estática que contém regras de negócio relacionadas com pessoas.
    /// Faz a ligação entre a camada de apresentação e a camada de dados.
    /// </summary>
    public static class Rules
   
    {
        /// <summary>
        /// Tenta inserir uma pessoa.
        /// Antes de inserir,verifica se já existe uma pessoa com o mesmo nome no mesmo condomínio.
        /// Se existir, lança DuplicadoException.
        /// </summary>
        /// <param name="p">Nome da pessoa a inserir.</param>
        /// <param name="condId">Identificador do condomínio.</param>
        /// <returns>True se a inserção correr bem.</returns>
        public static bool TentarInserirPessoa(PessoaLeve p, string condId)
        {
            if (Dados.ExistePessoa(condId, p.Nome))
                throw new DuplicadoException("A Pessoa já existe.");
            //Pergunta à camada de dados se já existe a pessoa

            return Dados.InserirPessoa(condId, p);
        }

        /// <summary>
        /// Devolve a lista de pessoas associadas a um condomínio.
        /// </summary>
        /// <param name="condId">Identificador do condomínio.</param>
        /// <returns>Lista de pessoas encontradas.</returns>
        public static List<PessoaBD> ListarPessoas(string condId)
        {
            return Dados.ObterPessoas(condId);
        }
    }
}