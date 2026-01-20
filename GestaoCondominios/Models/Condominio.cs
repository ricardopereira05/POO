/*
 *  <copyright file="Condominio.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe que representa um condomínio, contendo apenas os dados essenciais.</description>
 *  <date>06/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Representa um condomínio, guardando apenas os dados essenciais:
    /// nome, cidade, morada e o identificador único (condId).
    /// Toda a gestão de listas (pessoas, despesas, documentos, etc.)
    /// é feita na camada de dados (DL), seguindo o modelo NTier.
    /// </summary>
    public class Condominio
    {
        #region attributes

        /// <summary>
        /// Nome do condomínio.
        /// </summary>
        string nome;

        /// <summary>
        /// Cidade onde o condomínio se encontra.
        /// </summary>
        string cidade;

        /// <summary>
        /// Morada do condomínio.
        /// </summary>
        string morada;

        /// <summary>
        /// Identificador único do condomínio.
        /// Usado para associar todos os elementos ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region constructors

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Condominio()
        {
            nome = "Lagoa Park";
            cidade = "Barcelos";
            morada = "Rua da Pedreira n50";
            condId = "C0"; 
        }

        /// <summary>
        /// Construtor que permite definir os dados essenciais do condomínio.
        /// </summary>
        /// <param name="n">Nome do condomínio.</param>
        /// <param name="c">Cidade do condomínio.</param>
        /// <param name="m">Morada do condomínio.</param>
        /// <param name="condId">Identificador único do condomínio.</param>
        public Condominio(string n, string c, string m, string condId)
        {
            nome = n;
            cidade = c;
            morada = m;
            this.condId = condId;
        }
        //This.condId distingue o atributo condId do parâmetro condId

        #endregion

        #region properties

        /// <summary>
        /// Nome do condomínio.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        /// <summary>
        /// Cidade onde o condomínio se encontra.
        /// </summary>
        public string Cidade
        {
            get { return cidade; }
            set { cidade = value; }
        }

        /// <summary>
        /// Morada do condomínio.
        /// </summary>
        public string Morada
        {
            get { return morada; }
            set { morada = value; }
        }

        /// <summary>
        /// Identificador único do condomínio.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Condominio.
        /// </summary>
        ~Condominio() { }
    
        #endregion
    }
}