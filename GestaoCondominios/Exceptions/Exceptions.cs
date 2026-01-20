/*
 *  <copyright file="Exceptions.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Exceção personalizada usada para sinalizar elementos duplicados no sistema.</description>
 *  <date>16/12/2025</date>
 */

namespace GestaoCondominiosLib.Exceptions
{
    /// <summary>
    /// Exceção lançada quando se tenta inserir um elemento que já existe no sistema.
    /// Herda de ApplicationException e tem mensagens personalizadas.
    /// </summary>
    public class DuplicadoException : ApplicationException
    {
        /// <summary>
        /// Construtor por defeito com mensagem.
        /// </summary>
        public DuplicadoException() :  base("Elemento duplicado") { }
        //Chama o construtor da classe base (ApplicationException) com a mensagem "Elemento duplicado"

        /// <summary>
        /// Construtor que permite definir uma mensagem personalizada.
        /// </summary>
        public DuplicadoException(string s) : base(s) { }
        //string s é a mensagem que quero passar
        //base(s) enviar essa mensagem (s) para o construtor da classe base (ApplicationException) que é onde é guardada a mensagem da exceção

        /// <summary>
        /// Construtor que permite definir mensagem e exceção interna.
        /// </summary>
        public DuplicadoException(string s, Exception e) : base(s, e) { }
        //Permite criar a exceção com uma mensagem personalizada e uma exceção interna
    }
}
