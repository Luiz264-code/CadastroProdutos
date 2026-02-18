using System;
using System.Collections.Generic;

class Program
{
    static List<string> produtos = new List<string>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1 - Cadastrar Produto");
            Console.WriteLine("2 - Listar Produtos");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1:
                    CadastrarProduto();
                    break;

                case 2:
                    ListarProdutos();
                    break;

                case 0:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }

    static void CadastrarProduto()
    {
        string nome;

        while (true)
        {
            Console.Write("Digite o nome do produto: ");
            nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("Erro: nome não pode estar vazio.");
            }
            else
            {
                produtos.Add(nome);
                Console.WriteLine("Produto cadastrado com sucesso!");
                break;
            }
        }
    }

    static void ListarProdutos()
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado.");
            return;
        }

        Console.WriteLine("\n=== Produtos Cadastrados ===");
        foreach (var produto in produtos)
        {
            Console.WriteLine("- " + produto);
        }
    }
}
