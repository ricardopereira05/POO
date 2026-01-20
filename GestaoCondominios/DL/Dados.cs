/*
 *  <copyright file="Dados.cs" company="IPCA">
 *      Copyright (c) 2025 All Rights Reserved
 *  </copyright>
 *  <author>João Pereira</author>
 *  <email>a31505@alunos.ipca.pt</email>
 *  <description>Camada de dados responsável por guardar e ler informação de pessoas em ficheiro binário.</description>
 *  <date>14/12/2025</date>
 */

using GestaoCondominiosLib.BO;
using System.Runtime.Serialization.Formatters.Binary;

namespace GestaoCondominiosLib.DL
{
    /// <summary>
    /// Classe estática responsável por gerir pessoas.
    /// Guarda os dados numa lista em memória e num ficheiro binário.
    /// </summary>
    public class Dados

    {
        static List<PessoaBD> pessoas = new();
        static string ficheiro = "pessoas.bin";

        /// <summary>
        /// Verifica se já existe uma pessoa com o mesmo nome no mesmo condomínio.
        /// </summary>
        public static bool ExistePessoa(string condId, string nome)
        {
            foreach (PessoaBD p  in pessoas)
            {
                if (p.CondId ==condId && p.Nome == nome)
                    return true;
            }
             return false ;
        }

        /// <summary>
        /// Insere uma pessoa na lista e guarda no ficheiro binário.
        /// </summary>
        public static bool InserirPessoa(string condId, PessoaLeve p)
        {
            pessoas.Add(new PessoaBD(p.Nome, p.Email, p.Telefone, condId));
            Guardar("pessoas.bin");
            return true;
        }

        /// <summary>
        /// Obtém as pessoas associadas a um condomínio.
        /// </summary>
        public static List<PessoaBD> ObterPessoas(string condId)
        {
           // Ler(); 
            List<PessoaBD> resultado = new List<PessoaBD>();

            foreach (PessoaBD p in pessoas)
            {
                if (p.CondId == condId )
                 resultado.Add(p); 
            }
            return resultado;
        }

        /// <summary>
        /// Guarda toda a lista de pessoas no ficheiro binário.
        /// </summary>
        private static void Guardar(string fileName)
        {
            FileStream fs = new FileStream(fileName, FileMode.Create);
            BinaryFormatter bfw = new BinaryFormatter();
            bfw.Serialize(fs, pessoas);
            fs.Close();
        }

        /// <summary>
        /// Lê toda a lista de pessoas do ficheiro binário.
        /// </summary>
        private static void Ler()
        {
            if (!File.Exists(ficheiro)) return;
            Stream s = File.Open(ficheiro, FileMode.Open, FileAccess.Read);
            BinaryFormatter b = new BinaryFormatter();
            pessoas = (List<PessoaBD>)b.Deserialize(s);
            s.Close();
        }
    }
}