/*
 *  <copyright file="Documento.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe abstrata que representa um documento associado ao condomínio.</description>
 *  <date>07/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Classe base para qualquer documento do condomínio.
    /// Guarda o nome, o tipo, a data de criação e o identificador do condomínio.
    /// Como é abstrata, as subclasses implementam o método MostrarInformacaoDocumento().
    /// </summary>
    public abstract class Documento
    {
        #region atributes

        /// <summary>
        /// Nome do documento.
        /// </summary>
        string nome;

        /// <summary>
        /// Tipo do documento (ex: pdf).
        /// </summary>
        string tipo;

        /// <summary>
        /// Data em que o documento foi criado.
        /// </summary>
        DateTime dataCriacao;

        /// <summary>
        /// Identificador do condomínio ao qual este documento pertence.
        /// Permite associar o documento ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods

        /// <summary>
        /// Método abstrato que cada documento concreto deve implementar.
        /// </summary>
        public abstract string MostrarInformacaoDocumento();

        #endregion

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Documento()
        {
            nome = "POO";
            tipo = "pdf";
            dataCriacao = DateTime.Now;
            condId = "0"; 
        }

        /// <summary>
        /// Construtor que permite criar um documento com dados específicos.
        /// </summary>
        /// <param name="n">Nome do documento.</param>
        /// <param name="t">Tipo do documento.</param>
        /// <param name="dC">Data de criação.</param>
        /// <param name="condId">Identificador do condomínio ao qual o documento pertence.</param>
        public Documento(string n, string t, DateTime dC, string condId)
        {
            nome = n;
            tipo = t;
            dataCriacao = dC;
            this.condId = condId;
        }

        #endregion

        #region properties

        /// <summary>
        /// Nome do documento.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        /// <summary>
        /// Tipo do documento.
        /// </summary>
        public string Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

        /// <summary>
        /// Data de criação do documento.
        /// </summary>
        public DateTime DataCriacao
        {
            get { return dataCriacao; }
            set { dataCriacao = value; }
        }

        /// <summary>
        /// Identificador do condomínio ao qual este documento pertence.
        /// Usado para associar o documento ao condomínio correto na camada de dados.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Documento.
        /// </summary>
        ~Documento() { }

        #endregion
    }
}