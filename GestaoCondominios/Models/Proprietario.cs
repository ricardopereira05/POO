/*
 *  <copyright file="Proprietario.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe que representa um proprietário, herda da classe Pessoa e inclui a fração do condomínio.</description>
 *  <date>13/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Representa um proprietário no sistema.
    /// Herda os dados básicos da classe Pessoa e acrescenta a fração que lhe pertence,
    /// bem como o identificador do condomínio ao qual está associado.
    /// </summary>
    public class Proprietario : Pessoa
    {
        #region atributes

        /// <summary>
        /// Fração associada ao proprietário.
        /// </summary>
        string fracao;

        /// <summary>
        /// Identificador do condomínio ao qual o proprietário pertence.
        /// Permite associar o proprietário ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods
        #endregion methods

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Proprietario() : base()
        {
            fracao = "Proprietario sem fração";
        }

        /// <summary>
        /// Construtor que permite criar um proprietário com dados completos.
        /// </summary>
        /// <param name="n">Nome do proprietário.</param>
        /// <param name="e">Email do proprietário.</param>
        /// <param name="t">Telefone do proprietário.</param>
        /// <param name="fracao">Fração pertencente ao proprietário.</param>
        /// <param name="condId">Identificador do condomínio ao qual pertence.</param>
        public Proprietario(string n, string e, string t, string fracao, string condId)
            : base(n, e, t, condId)
        {
            this.fracao = fracao;
        }

        #endregion

        #region properties

        /// <summary>
        /// Fração pertencente ao proprietário.
        /// </summary>

        public string Fracao
        {
            get { return fracao; }
            set { fracao = value; }
        }

        #endregion

        #region overrides

        /// <summary>
        /// Implementação simples do método abstrato da classe Pessoa.
        /// </summary>
        public override bool MostrarDados()
        {
            return true;
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Proprietario.
        /// </summary>
        ~Proprietario() { }

        #endregion
    }
}