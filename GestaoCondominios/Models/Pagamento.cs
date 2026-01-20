/*
 *  <copyright file="Pagamento.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe abstrata que representa um pagamento efetuado no sistema de gestão de condomínios.</description>
 *  <date>06/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Classe base para qualquer pagamento feito no condomínio.
    /// Guarda a fração, o valor pago, a data, o método utilizado
    /// e o identificador do condomínio ao qual pertence.
    /// Por ser abstrata, obriga as subclasses a implementar o método PagamentoValido().
    /// </summary>
    public abstract class Pagamento
    {
        #region atributes

        /// <summary>
        /// Fração à qual o pagamento pertence.
        /// </summary>
        string fracao;

        /// <summary>
        /// Valor pago na operação.
        /// </summary>
        double valorPago;

        /// <summary>
        /// Data em que o pagamento foi realizado.
        /// </summary>
        DateTime dataPagamento;

        /// <summary>
        /// Método utilizado para efetuar o pagamento.
        /// </summary>
        string metodoPagamento;

        /// <summary>
        /// Identificador do condomínio ao qual este pagamento pertence.
        /// Permite associar o pagamento ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods

        /// <summary>
        /// Método abstrato que cada tipo de pagamento deve implementar.
        /// Serve para validar se o pagamento é válido.
        /// </summary>
        public abstract bool PagamentoValido();

        #endregion methods

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Pagamento()
        {
            fracao = "A1";
            valorPago = 200;
            dataPagamento = DateTime.Now;
            metodoPagamento = "Multibanco";
            condId = "0"; // valor por defeito
        }

        /// <summary>
        /// Construtor que permite criar um pagamento com dados específicos.
        /// </summary>
        /// <param name="f">Fração associada.</param>
        /// <param name="vP">Valor pago.</param>
        /// <param name="dP">Data do pagamento.</param>
        /// <param name="mP">Método utilizado.</param>
        /// <param name="condId">Identificador do condomínio ao qual o pagamento pertence.</param>
        public Pagamento(string f, double vP, DateTime dP, string mP, string condId)
        {
            fracao = f;
            valorPago = vP;
            dataPagamento = dP;
            metodoPagamento = mP;
            this.condId = condId;
        }

        #endregion

        #region properties

        /// <summary>
        /// Fração associada ao pagamento.
        /// </summary>
        public string Fracao
        {
            get { return fracao; }
            set { fracao = value; }
        }

        /// <summary>
        /// Valor pago.
        /// </summary>
        public double ValorPago
        {
            get { return valorPago; }
            set { valorPago = value; }
        }

        /// <summary>
        /// Data em que o pagamento foi efetuado.
        /// </summary>
        public DateTime DataPagamento
        {
            get { return dataPagamento; }
            set { dataPagamento = value; }
        }

        /// <summary>
        /// Método utilizado no pagamento.
        /// </summary>
        public string MetodoPagamento
        {
            get { return metodoPagamento; }
            set { metodoPagamento = value; }
        }

        /// <summary>
        /// Identificador do condomínio ao qual este pagamento pertence.
        /// Usado para associar o pagamento ao condomínio correto na camada de dados.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Pagamento.
        /// </summary>
        ~Pagamento() { }

        #endregion
    }
}