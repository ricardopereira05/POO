/*
 *  <copyright file="IPessoa.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Interface que obriga as classes a implementar o método MostrarDados().</description>
 *  <date>14/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Interface simples que define o método obrigatório para mostrar os dados de uma pessoa.
    /// Qualquer classe que implemente esta interface fornece a sua própria versão do método.
    /// </summary>
    public interface IPessoa
    {
        /// <summary>
        /// Método responsável por apresentar os dados da pessoa.
        /// </summary>
        bool MostrarDados();


    }
}