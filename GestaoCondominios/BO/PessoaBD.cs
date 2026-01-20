/*
 *  <copyright file="PessoaBD.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe que representa uma pessoa tal como é guardada.</description>
 *  <date>18/12/2025</date>
 */

namespace GestaoCondominiosLib.BO
{
    /// <summary>
    /// Representa uma pessoa armazenada.
    /// Inclui nome, email, telefone, data de criação e o condomínio associado.
    /// </summary>
    [Serializable] //A classe é marcada como Serializable para poder ser guardada e carregada do ficheiro binário
    public class PessoaBD
    {
        /// <summary>
        /// Nome da pessoa.
        /// </summary>
        public string Nome {get; set;}

        /// <summary>
        /// Email da pessoa.
        /// </summary>
        public string Email {get; set;}

        /// <summary>
        /// Contacto telefónico da pessoa.
        /// </summary>
        public string Telefone {get; set;}

        /// <summary>
        /// Data em que o registo foi criado.
        /// </summary>
        public DateTime DataCriacao {get; set;}

        /// <summary>
        /// Identificador do condomínio ao qual a pessoa pertence.
        /// </summary>
        public string CondId {get; set;}

        /// <summary>
        /// Construtor por defeito.
        /// </summary>
        public PessoaBD()
        {
        }

        /// <summary>
        /// Construtor que permite criar um registo completo de pessoa.
        /// </summary>
        /// <param name="nome">Nome da pessoa.</param>
        /// <param name="email">Email da pessoa.</param>
        /// <param name="telefone">Telefone da pessoa.</param>
        /// <param name="condId">Identificador do condomínio.</param>
        public PessoaBD(string nome, string email, string telefone, string condId)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
            DataCriacao = DateTime.Now;
            CondId = condId;
        }
    }
}