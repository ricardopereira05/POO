/*
 *  <copyright file="Reuniao.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe abstrata que representa uma reunião realizada para gestão de condomínios.</description>
 *  <date>07/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Classe base para qualquer reunião do condomínio.
    /// Guarda a data, o local, os assuntos tratados
    /// e o identificador do condomínio ao qual pertence.
    /// Por ser abstrata, obriga as subclasses a implementar o método MostrarInformacaoReuniao().
    /// </summary>
    public abstract class Reuniao
    {
        #region atributes

        /// <summary>
        /// Data em que a reunião ocorreu.
        /// </summary>
        DateTime dataReuniao;

        /// <summary>
        /// Local onde a reunião foi realizada.
        /// </summary>
        string localReuniao;

        /// <summary>
        /// Assuntos discutidos durante a reunião.
        /// </summary>
        string assuntosTratados;

        /// <summary>
        /// Identificador do condomínio ao qual esta reunião pertence.
        /// Permite associar a reunião ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods

        /// <summary>
        /// Método abstrato que cada tipo de reunião deve implementar.
        /// </summary>
        public abstract bool MostrarInformacaoReuniao();

        #endregion methods

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Reuniao()
        {
            dataReuniao = DateTime.Now;
            localReuniao = "Sala de Reuniões";
            assuntosTratados = "Manutenção do Edifício";
            condId = "0"; // valor por defeito
        }

        /// <summary>
        /// Construtor que permite criar uma reunião com dados específicos.
        /// </summary>
        /// <param name="dR">Data da reunião.</param>
        /// <param name="lR">Local da reunião.</param>
        /// <param name="aT">Assuntos tratados.</param>
        /// <param name="condId">Identificador do condomínio ao qual a reunião pertence.</param>
        public Reuniao(DateTime dR, string lR, string aT, string condId)
        {
            dataReuniao = dR;
            localReuniao = lR;
            assuntosTratados = aT;
            this.condId = condId;
        }

        #endregion

        #region properties

        /// <summary>
        /// Data da reunião.
        /// </summary>
        public DateTime DataReuniao
        {
            get { return dataReuniao; }
            set { dataReuniao = value; }
        }

        /// <summary>
        /// Local onde a reunião decorreu.
        /// </summary>
        public string LocalReuniao
        {
            get { return localReuniao; }
            set { localReuniao = value; }
        }

        /// <summary>
        /// Assuntos discutidos na reunião.
        /// </summary>
        public string AssuntosTratadosReuniao
        {
            get { return assuntosTratados; }
            set { assuntosTratados = value; }
        }

        /// <summary>
        /// Identificador do condomínio ao qual esta reunião pertence.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Reuniao.
        /// </summary>
        ~Reuniao() { }

        #endregion
    }
}