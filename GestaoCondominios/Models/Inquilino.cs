/*
 *  <copyright file="Inquilino.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe que representa um inquilino, herda da classe Pessoa e inclui o nome do proprietário.</description>
 *  <date>13/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Representa um inquilino no sistema. 
    /// Herda os dados básicos da classe Pessoa e acrescenta o nome do proprietário
    /// e o identificador do condomínio ao qual pertence.
    /// </summary>
    public class Inquilino : Pessoa


    {
        #region atributes

        /// <summary>
        /// Nome do proprietário responsável pela fração onde o inquilino reside.
        /// </summary>
        string nomeProprietario;


        #endregion

        #region methods
        #endregion methods

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Inquilino() : base()
        {
            nomeProprietario = "João Pereira";
        }

        /// <summary>
        /// Construtor que permite criar um inquilino com dados completos.
        /// </summary>
        /// <param name="n">Nome do inquilino.</param>
        /// <param name="e">Email do inquilino.</param>
        /// <param name="t">Telefone do inquilino.</param>
        /// <param name="nP">Nome do proprietário.</param>
        /// <param name="condId">Identificador do condomínio.</param>
        public Inquilino(string n, string e, string t, string nP, string condId)
            : base(n, e, t, condId)
        {
            nomeProprietario = nP;

        }

        #endregion

        #region properties

        /// <summary>
        /// Nome do proprietário associado ao inquilino.
        /// </summary>
        public string NomeProprietario
        {
            get { return nomeProprietario; }
            set { nomeProprietario = value; }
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
        /// Destrutor da classe Inquilino.
        /// </summary>
        ~Inquilino() { }
        #endregion
    }
}