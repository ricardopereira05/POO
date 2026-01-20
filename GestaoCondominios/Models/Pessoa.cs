/*
 *  <copyright file="Pessoa.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Classe que representa uma pessoa no sistema de gestão de condomínios.</description>
 *  <date>07/11/2025</date>
 */

namespace GestaoCondominiosLib.Models
{
    /// <summary>
    /// Classe base para qualquer pessoa do sistema.
    /// Guarda nome, email, telefone e o identificador do condomínio ao qual pertence.
    /// Por ser abstrata, obriga as subclasses a implementar o método MostrarDados().
    /// </summary>
    public abstract class Pessoa : IPessoa
    //É uma classe abstrata - não pode ser instanciada diretamente
    //Como a classe é abstrata, ola não implementa o método, apenas o declara

    {
        #region atributes

        /// <summary>
        /// Nome da pessoa.
        /// </summary>
        string nome;
    
        /// <summary>
        /// Email da pessoa.
        /// </summary>
        string email;

        /// <summary>
        /// Contacto telefónico da pessoa.
        /// </summary>
        string telefone;

        /// <summary>
        /// Identificador do condomínio ao qual a pessoa pertence.
        /// Permite associar a pessoa ao condomínio correto.
        /// </summary>
        string condId;

        #endregion

        #region methods

        /// <summary>
        /// Método abstrato que cada tipo de pessoa deve implementar.
        /// </summary>
        public abstract bool MostrarDados();

        #endregion methods

        #region constructors 

        /// <summary>
        /// Construtor por defeito com valores de exemplo.
        /// </summary>
        public Pessoa()
        {
            nome = "João";
            email = "a31505@alunos.ipca.pt";
            telefone = "912345678";
            condId = "0";
        }

        /// <summary>
        /// Construtor que permite criar uma pessoa com dados específicos.
        /// </summary>
        /// <param name="n">Nome da pessoa.</param>
        /// <param name="e">Email da pessoa.</param>
        /// <param name="t">Telefone da pessoa.</param>
        /// <param name="condId">Identificador do condomínio ao qual a pessoa pertence.</param>
        public Pessoa(string n, string e, string t, string condId)
        {
            nome = n;
            email = e;
            telefone = t;
            this.condId = condId;
        }

        #endregion

        #region properties

        /// <summary>
        /// Nome da pessoa.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }    

        /// <summary>
        /// Email da pessoa.
        /// </summary>
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        /// <summary>
        /// Contacto telefónico da pessoa.
        /// </summary>
        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        /// <summary>
        /// Identificador do condomínio ao qual a pessoa pertence.
        /// Usado para associar a pessoa ao condomínio correto na camada de dados.
        /// </summary>
        public string CondId
        {
            get { return condId; }
            set { condId = value; }
        }

        #endregion

        #region destructor

        /// <summary>
        /// Destrutor da classe Pessoa.
        /// </summary>
        ~Pessoa() { }

        #endregion
    }
}