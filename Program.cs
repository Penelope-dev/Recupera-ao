using switch_case___pratica_com_atividades_de_estudo;

Ingresso ingresso = null;

int escolha = -1;

while (escolha != 0)
{
    Console.WriteLine($"ESCOLHA UMA DAS OPÇOES ABAIXO: 1 - Comprar ingressos | 2 - Mostrar compra | 3 - Mostrar valor total | 0 - Sair");
    escolha = int.Parse(Console.ReadLine());

    switch (escolha)
    { 
        case 1:

        ingresso = new Ingresso();

        Console.WriteLine("Evento: ");
        ingresso.Evento = Console.ReadLine();

        Console.WriteLine("Preço: ");
        ingresso.Preco = double.Parse(Console.ReadLine());

        Console.WriteLine("Quantidade: ");
        ingresso.Quantidade = int.Parse(Console.ReadLine());
        break;

    case 2:
        if (ingresso == null)
        {
            Console.WriteLine("Nenhum cadastro até então!");
        }
        else
        {
            Console.WriteLine($"Evento: {ingresso.Evento} | Preço: {ingresso.Preco} | Quantidade: {ingresso.Quantidade}");
        }
        break;

    case 3:
        if (ingresso == null)
        {
            Console.WriteLine("Nenhum cadastro até então!");
        }
        else
        {
            Console.WriteLine($"Valor total da sua compra: R$ {ingresso.TotalCompra()}");
        }
        break;

    case 0:
    default:
        Console.WriteLine("Saindo do programa . . .");
        break;

    }
}

