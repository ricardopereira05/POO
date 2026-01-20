/*
 *  <copyright file="Program.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Programa de teste que utiliza várias classes do sistema de gestão de condomínios.</description>
 *  <date>10/11/2025</date>
 */

using GestaoCondominiosLib.BO; 
using GestaoCondominiosLib.BRL;
using GestaoCondominiosLib.Exceptions;
using GestaoCondominiosLib.Models;

namespace UsaTudo
{
    /// <summary>
    /// Classe usada para testar o funcionamento das classes.
    /// </summary>
    class Program //internal porque apenas é usada aqui, não noutros projetos
    {
        /// <summary>
        /// Aqui são criados objetos e chamadas funções para validar o comportamento do sistema.
        /// </summary>
        static void Main()
        {
            string condId = "C1";

            Condominio c = new Condominio("Lagoa Park", "Barcelos", "Rua da Pedreira", condId);

            Pessoa p1 = new Inquilino("Carlos Silva", "carlos@gmail.com", "912345678", "João Pereira", condId);
            Pessoa p2 = new Proprietario("Maria Oliveira", "maria@gmail.com", "911111111", "A1", condId);

            PessoaLeve pl = new PessoaLeve("Maria Oliveira", "maria@gmail.com", "911111111");

            try
            {
                Rules.TentarInserirPessoa(pl, condId);
                Rules.TentarInserirPessoa(pl, condId); 
            }
            catch (DuplicadoException)
            {
                // Exceção esperada ao tentar inserir duplicado
            }
           
            DespesaAgua d = new DespesaAgua("Água Janeiro", 30, DateTime.Now, condId) ;

            DocumentoPDF doc = new DocumentoPDF("Ata Janeiro", "pdf", DateTime.Now, condId);

            var listaPessoas = Rules.ListarPessoas(condId);
        }
    }
}

