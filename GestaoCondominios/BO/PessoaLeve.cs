/*
 *  <copyright file="PessoaLeve.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe simples que representa uma pessoa com dados essenciais.</description>
 *  <date>18/12/2025</date>
 */

namespace GestaoCondominiosLib.BO
{
    /// <summary>
    /// Representa uma pessoa com dados básicos (nome, email e telefone).
    /// Usada para transferir informação de forma leve entre camadas.
    /// </summary>
    public class PessoaLeve
    {
        /// <summary>
        /// Nome da pessoa.
        /// </summary>
        public string Nome {get; set;}
        ///get devolve o valor da propriedade, set altera o valor à propriedade

        /// <summary>
        /// Email da pessoa.
        /// </summary>
        public string Email {get; set;}

        /// <summary>
        /// Contacto telefónico da pessoa.
        /// </summary>
        public string Telefone {get; set;}

        /// <summary>
        /// Construtor por defeito.
        /// </summary>
        public PessoaLeve() { }

        /// <summary>
        /// Construtor que permite criar uma pessoa com dados completos.
        /// </summary>
        /// <param name="nome">Nome da pessoa.</param>
        /// <param name="email">Email da pessoa.</param>
        /// <param name="telefone">Telefone da pessoa.</param>
        public PessoaLeve(string nome, string email, string telefone)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
        }
    }
}