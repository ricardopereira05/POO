/*
 *  <copyright file="Quota.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe abstrata que representa a quota mensal associada a uma fração do condomínio.</description>
 *  <date>06/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Representa a quota mensal de uma fração.
    /// Guarda o valor mensal, a fração associada
    /// e o identificador do condomínio ao qual pertence.
    /// Por ser abstrata, obriga as subclasses a implementar o método MostrarInformacaoQuota().
    /// </summary>
    public abstract class Quota
    {
        #region atributes

        /// <summary>
        /// Fração à qual a quota pertence.
        /// </summary>
        string fracao;

        /// <summary>
        /// Valor mensal da quota.
        /// </summary>
        double valorMensal;

        /// <summary>
        /// Identificador do condomínio ao qual esta quota pertence.
        /// Permite associar a quota ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods

        /// <summary>
        /// Método abstrato que cada tipo de quota deve implementar.
        /// </summary>
        public abstract bool MostrarInformacaoQuota();

        #endregion methods

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Quota()
        {
            fracao = "A1";
            valorMensal = 50;
            condId = "0"; // valor por defeito
        }

        /// <summary>
        /// Construtor que permite criar uma quota com dados específicos.
        /// </summary>
        /// <param name="f">Fração associada.</param>
        /// <param name="vM">Valor mensal.</param>
        /// <param name="condId">Identificador do condomínio ao qual a quota pertence.</param>
        public Quota(string f, double vM, string condId)
        {
            fracao = f;
            valorMensal = vM;
            this.condId = condId;
        }

        #endregion

        #region properties

        /// <summary>
        /// Fração associada à quota.
        /// </summary>
        public string Fracao
        {
            get { return fracao; }
            set { fracao = value; }
        }

        /// <summary>
        /// Valor mensal da quota.
        /// </summary>
        public double ValorMensal
        {
            get { return valorMensal; }
            set { valorMensal = value; }
        }

        /// <summary>
        /// Identificador do condomínio ao qual esta quota pertence.
        /// Usado para associar a quota ao condomínio correto na camada de dados.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Quota.
        /// </summary>
        ~Quota() { }

        #endregion
    }
}