/*
 *  <copyright file="DocumentoPDF.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Implementação concreta de um documento em formato PDF.</description>
 *  <date>27/12/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Documento específico do tipo PDF. 
    /// Herda da classe abstrata Documento.
    /// </summary>
    public class DocumentoPDF : Documento
    {
        /// <summary>
        /// Construtor por defeito que usa os valores definidos na classe base.
        /// </summary>
        public DocumentoPDF() : base()
        {
        }

        /// <summary>
        /// Construtor que permite criar um documento PDF com dados específicos.
        /// </summary>
        /// <param name="n">Nome do documento.</param>
        /// <param name="t">Tipo do documento.</param>
        /// <param name="d">Data de criação.</param>
        /// <param name="condId">Identificador do condomínio ao qual o documento pertence.</param>
        public DocumentoPDF(string n, string t, DateTime d, string condId)
            : base(n, t, d, condId)
        {
        }

        /// <summary>
        /// Implementação simples do método abstrato da classe Documento.
        /// </summary>
        /// <returns>Nome do documento.</returns>
        public override string MostrarInformacaoDocumento()
        {
            return Nome;
        }
    }
}