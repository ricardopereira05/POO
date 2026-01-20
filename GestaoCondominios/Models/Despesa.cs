/*
 *  <copyright file="Despesa.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe abstrata que representa uma despesa no sistema de gestão de condomínios.</description>
 *  <date>06/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Classe base para qualquer tipo de despesa do condomínio.
    /// Guarda a descrição, o valor, a data e o identificador do condomínio.
    /// Por ser abstrata, obriga as subclasses a implementar o método MostrarInformacaoDespesa().
    /// </summary>
    public abstract class Despesa

    {
        #region attributes

        /// <summary>
        /// Descrição que identifica a despesa.
        /// </summary>
        string descricao;

        /// <summary>
        /// Valor associado à despesa.
        /// </summary>
        double valor;

        /// <summary>
        /// Data em que a despesa foi registada.
        /// </summary>
        DateTime dataDespesa;

        /// <summary>
        /// Identificador do condomínio ao qual esta despesa pertence.
        /// Permite associar a despesa ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods

        /// <summary>
        /// Método abstrato que cada despesa concreta vai implementar.
        /// </summary>
        public abstract bool MostrarInformacaoDespesa();
    
        #endregion methods

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Despesa()
        {
            descricao = "Manutenção Elevador";
            valor = 150;
            dataDespesa = DateTime.Now;
            condId = "0"; 
        }        

        /// <summary>
        /// Construtor que permite criar uma despesa com dados.
        /// </summary>
        /// <param name="d">Descrição da despesa.</param>
        /// <param name="v">Valor da despesa.</param>
        /// <param name="dD">Data da despesa.</param>
        /// <param name="condId">Identificador do condomínio.</param>
        public Despesa(string d, double v, DateTime dD, string condId)
        {
            descricao = d;
            valor = v;
            dataDespesa = dD;
            this.condId = condId;
        }

        #endregion

        #region properties

        /// <summary>
        /// Descrição da despesa.
        /// </summary>
        public string Descricao
        {
            get { return descricao; }
            set { descricao = value;}
        }
        ///get devolve o valor da propriedade, set altera o valor à propriedade

        /// <summary>
        /// Valor monetário da despesa.
        /// </summary>
        public double Valor
        {
            get { return valor; }
            set { valor = value; }
        }

        /// <summary>
        /// Data em que a despesa ocorreu.
        /// </summary>
        public DateTime DataDespesa
        {
            get { return dataDespesa; }
            set { dataDespesa = value; }
        }

        /// <summary>
        /// Identificador do condomínio ao qual esta despesa pertence.
        /// Usado para associar a despesa ao condomínio correto na camada de dados.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Despesa.
        /// </summary>
        ~Despesa() { }

        #endregion
    }
}