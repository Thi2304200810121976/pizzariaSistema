
using System;
using System.Collections.Generic;

namespace Pedidos_da_pizzaria_2._0
{
    public abstract class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }

        public Produto(string nome, decimal preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public virtual void ExibirInformacoes()
        {
            Console.WriteLine($"{Nome} - R$ {Preco:F2}");
        }
    }

    public class Pizza : Produto
    {
        public string Tamanho { get; set; }

        public Pizza(string sabor, string tamanho, decimal preco)
            : base("Pizza " + sabor, preco)
        {
            Tamanho = tamanho;
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine(
                $"{Nome} - {Tamanho} - R$ {Preco:F2}"
            );
        }
    }


    public class Bebida : Produto
    {
        public string Volume { get; set; }

        public Bebida(string nome, string volume, decimal preco)
            : base(nome, preco)
        {
            Volume = volume;
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine(
                $"{Nome} - {Volume} - R$ {Preco:F2}"
            );
        }
    }

    public class ItemPedido
    {
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }

        public ItemPedido(Produto produto, int quantidade)
        {
            Produto = produto;
            Quantidade = quantidade;
        }

        public decimal CalcularSubtotal()
        {
            return Produto.Preco * Quantidade;
        }
    }

    public class Pedido
    {
        public List<ItemPedido> Itens { get; private set; }

        public Pedido()
        {
            Itens = new List<ItemPedido>();
        }

        public void AdicionarItem(Produto produto, int quantidade)
        {
            ItemPedido existente = Itens.Find(
                item => item.Produto == produto
            );

            if (existente != null)
            {
                existente.Quantidade += quantidade;
            }
            else
            {
                Itens.Add(new ItemPedido(produto, quantidade));
            }

            Console.WriteLine("Produto adicionado ao pedido!");
        }

        public void VisualizarPedido()
        {
            if (Itens.Count == 0)
            {
                Console.WriteLine("Seu pedido está vazio!");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("========== SEU PEDIDO ==========");

            for (int i = 0; i < Itens.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1} - {Itens[i].Produto.Nome} | " +
                    $"Quantidade: {Itens[i].Quantidade} | " +
                    $"Subtotal: R$ {Itens[i].CalcularSubtotal():F2}"
                );
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"TOTAL: R$ {CalcularTotal():F2}");
            Console.WriteLine("================================");
        }

        public void RemoverItem(int indice)
        {
            if (indice >= 0 && indice < Itens.Count)
            {
                Itens.RemoveAt(indice);
                Console.WriteLine("Item removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Item inválido!");
            }
        }

        public decimal CalcularTotal()
        {
            decimal total = 0;

            foreach (ItemPedido item in Itens)
            {
                total += item.CalcularSubtotal();
            }

            return total;
        }
    }

    class Program
    {
        static List<Produto> cardapio = new List<Produto>();
        static Pedido pedido = new Pedido();

        static void Main(string[] args)
        {
            CadastrarProdutos();

            int opcao;

            do
            {
                Console.WriteLine();
                Console.WriteLine("================================");
                Console.WriteLine("        PIZZARIA DELÍCIA");
                Console.WriteLine("================================");
                Console.WriteLine("1 - Visualizar Produtos");
                Console.WriteLine("2 - Visualizar Itens do Pedido");
                Console.WriteLine("3 - Remover Itens do Pedido");
                Console.WriteLine("4 - Finalizar Pedido");
                Console.WriteLine("================================");
                Console.Write("Escolha uma opção: ");

                opcao = LerInteiro();

                switch (opcao)
                {
                    case 1:
                        VisualizarProdutos();
                        break;

                    case 2:
                        pedido.VisualizarPedido();
                        break;

                    case 3:
                        RemoverItens();
                        break;

                    case 4:
                        if (FinalizarPedido())
                        {
                            return;
                        }
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

            } while (true);
        }

        static void CadastrarProdutos()
        {
            cardapio.Add(new Pizza("Calabresa", "Pequena", 25m));
            cardapio.Add(new Pizza("Calabresa", "Média", 35m));
            cardapio.Add(new Pizza("Calabresa", "Grande", 45m));

            cardapio.Add(new Pizza("Mussarela", "Pequena", 23m));
            cardapio.Add(new Pizza("Mussarela", "Média", 33m));
            cardapio.Add(new Pizza("Mussarela", "Grande", 43m));

            cardapio.Add(new Pizza("Portuguesa", "Pequena", 28m));
            cardapio.Add(new Pizza("Portuguesa", "Média", 38m));
            cardapio.Add(new Pizza("Portuguesa", "Grande", 48m));

            cardapio.Add(new Bebida("Coca-Cola", "2 Litros", 12m));
            cardapio.Add(new Bebida("Guaraná", "2 Litros", 10m));
            cardapio.Add(new Bebida("Água", "500 ml", 4m));
            cardapio.Add(new Bebida("Suco", "1 Litro", 9m));
        }

        static void VisualizarProdutos()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== CARDÁPIO ==========");

                for (int i = 0; i < cardapio.Count; i++)
                {
                    Console.Write((i + 1) + " - ");
                    cardapio[i].ExibirInformacoes();
                }

                Console.WriteLine("0 - Voltar ao menu principal");
                Console.Write("Escolha o produto: ");

                int escolha = LerInteiro();

                if (escolha == 0)
                {
                    break;
                }

                if (escolha < 1 || escolha > cardapio.Count)
                {
                    Console.WriteLine("Produto inválido!");
                    continue;
                }

                Produto produtoEscolhido = cardapio[escolha - 1];

                Console.Write("Digite a quantidade: ");
                int quantidade = LerInteiro();

                if (quantidade <= 0)
                {
                    Console.WriteLine("Quantidade inválida!");
                    continue;
                }

                pedido.AdicionarItem(produtoEscolhido, quantidade);
            }
        }

        static void RemoverItens()
        {
            if (pedido.Itens.Count == 0)
            {
                Console.WriteLine("Não existem itens para remover!");
                return;
            }

            pedido.VisualizarPedido();

            Console.Write("Digite o número do item que deseja remover: ");

            int numero = LerInteiro();

            if (numero < 1 || numero > pedido.Itens.Count)
            {
                Console.WriteLine("Número de item inválido!");
                return;
            }

            pedido.RemoverItem(numero - 1);
        }

        static bool FinalizarPedido()
        {
            if (pedido.Itens.Count == 0)
            {
                Console.WriteLine(
                    "Não é possível finalizar um pedido vazio!"
                );

                return false;
            }

            Console.WriteLine();
            Console.WriteLine("========== PEDIDO FINALIZADO ==========");

            pedido.VisualizarPedido();

            Console.WriteLine();
            Console.WriteLine("Obrigado pela preferência!");
            Console.WriteLine("Volte sempre à Pizzaria Delícia!");
            Console.WriteLine("Pressione qualquer tecla para sair...");

            Console.ReadKey();

            return true;
        }

        static int LerInteiro()
        {
            int valor;

            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Digite um número válido: ");
            }

            return valor;
        }
    }
}
