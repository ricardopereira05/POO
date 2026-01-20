/*
 *  <copyright file="DespesaAgua.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Despesa concreta associada ao consumo de água.</description>
 *  <date>27/12/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Representa uma despesa de água. É uma implementação concreta da classe abstrata Despesa.
    /// Inclui descrição, valor, data e o identificador do condomínio (condId).
    /// </summary>
    public class DespesaAgua : Despesa
    {
        /// <summary>
        /// Construtor por defeito que usa os valores definidos na classe base.
        /// </summary>
        public DespesaAgua() : base()
        {
        }

        /// <summary>
        /// Construtor que permite criar uma despesa de água com dados específicos.
        /// </summary>
        /// <param name="d">Descrição da despesa.</param>
        /// <param name="v">Valor da despesa.</param>
        /// <param name="data">Data da despesa.</param>
        /// <param name="condId">Identificador do condomínio ao qual esta despesa pertence.</param>
        public DespesaAgua(string d, double v, DateTime data, string condId)
            : base(d, v, data, condId)
        {
        }

        /// <summary>
        /// Implementação do método abstrato da classe Despesa.
        /// </summary>
        public override bool MostrarInformacaoDespesa()
        {
            return true;
        }
    }
}