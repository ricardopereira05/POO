using GestaoCondominiosLib.BO; 
using GestaoCondominiosLib.BRL; 
using GestaoCondominiosLib.Exceptions; 

namespace Testes
{
    [TestClass]

    public class PessoaTestes
    {
        [TestMethod]
        public void InserirPessoaValida()
        {
            // Arrange preparar o teste (criar objetos, dados e variáveis)
            string condId = "C1";
            PessoaLeve p = new PessoaLeve("Ricardo", "r@teste.com" , "912345678");

            // Act executar o método 
            bool resultado = Rules.TentarInserirPessoa (p, condId);

            // Assert verificar se o resultado foi o esperado
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void InserirPessoaDuplicada()
        {
            // Arrange preparar o teste (criar objetos dados variáveis)
            string condId = "C2";
            PessoaLeve p = new PessoaLeve("Ana", "ana@teste.com", "933333333");
            Rules.TentarInserirPessoa(p, condId);
        
            // Act +Assert executar o método e verificar se lança a exceção 
            Assert.Throws<DuplicadoException>(() => Rules.TentarInserirPessoa(p, condId));
            //lançado DuplicadoException

        }

        [TestMethod]
        public void ListarPessoas()
        {
            // Arrange preparar o teste (criar objetos , dados e variáveis)
            string condId = "C3";
            PessoaLeve p = new PessoaLeve("Joao", "j@teste.com", "955555555");
            Rules.TentarInserirPessoa(p, condId);
     
            // Act executar o método que queremos testar
             List<PessoaBD> lista = Rules.ListarPessoas(condId);
            //Chamar o método que devolve a lista de pessoas do condomínio

            // Assert verificar se o resultado foi o esperado
            Assert.IsTrue(lista.Count > 0);
        }
    }
}