class Program
{
    static void Main()
    {
        string nomeProduto;
        double preco;
        int quantidadeEmEstoque;
        string resposta;

            Console.Write("BEM VINDO AO SISTEMA DE CADASTRO DE PRODUTOS\n\n");

        while (true)
        {
            Console.Write("Qual Produto deseja inserir? \n");
            nomeProduto = Console.ReadLine();

            Console.Write("Qual o Preço do Produto? \n");
            preco = double.Parse(Console.ReadLine());

            Console.Write("Qual a quantidade que tem em estoque? \n");
            quantidadeEmEstoque = int.Parse(Console.ReadLine());

            Console.Write(" \n\n PRODUTO CADASTRADO COM SUCESSO \n\n SEGUE A ESPECIFICAÇÕES: \n\n");

            Console.Write("Produto: " + nomeProduto + "\n");
            Console.Write("Preço: " + preco + "\n");
            Console.Write("Quantidade: " + quantidadeEmEstoque + "\n");

            Console.Write("\n\n PARA CONTINUAR CADASTRANDO OS PRODUTOS DIGITE (s) SE NÃO DIGITE (n) \n\n");
            resposta = Console.ReadLine();

            if (resposta.ToLower() != "s")
            {
                break;
            }

            Console.WriteLine("\n--------------------\n ");

        }

            Console.WriteLine("\n\n ------------Programa encerrado------------");
    }
}
