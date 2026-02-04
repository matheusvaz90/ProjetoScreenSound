//Screen Sound

using System.Runtime.InteropServices;

string mensagemDeBoasVindas = "\nBoas Vindas ao Screen sound";

Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
bandasRegistradas.Add("U2", new List<int>{10, 9, 8});
bandasRegistradas.Add("Pink Floyd", new List<int>{10, 9, 9});
bandasRegistradas.Add("Metallica", new List<int>());
void ExibirLogo()
{
     Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");    
     Console.WriteLine(mensagemDeBoasVindas);
}
void ExibirOpcoesDoMenu()
{
    ExibirLogo();
    Console.WriteLine("\nDigite 1 para registrar uma banda:");
    Console.WriteLine("Digite 2 para mostrar todas as bandas: ");
    Console.WriteLine("Digite 3 para avaliar uma banda:");
    Console.WriteLine("Digite 4 para exibir a média de uma banda:");
    Console.WriteLine("Digite 0 para sair:");

    Console.Write("\nDigite a sua opção: ");
   string opcaoEscolhida = Console.ReadLine()!;
   int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);
    switch (opcaoEscolhidaNumerica)
    {
        case 1: RegistrarBanda();
        break;
        case 2: MostrarBandasRegistradas();
        break;
        case 3: AvaliarUmaBanda();  
        break;
        case 4: ExibirMediaBanda();
        break;
        case 0: Console.WriteLine("Até a próxima!");
        break;
        default: Console.WriteLine("Opção inválida!");
        break;
            }
}

void RegistrarBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Registro das bandas");
    Console.Write("Digite o nome da banda que deseja registrar: ");
    string nomeDaBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeDaBanda, new List<int>());
    Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso ");
    
    Thread.Sleep(1000);
    Console.Clear();
    
    ExibirOpcoesDoMenu();
}




void MostrarBandasRegistradas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Exibindo todas as bandas registradas");
  

    foreach (string banda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    Console.WriteLine("\nPressione uma tecla para voltar ao menu principal.");
    Console.ReadKey();
    Console.Clear();
    
    ExibirOpcoesDoMenu();
}


void ExibirTituloDaOpcao(string titulo)
{
    int quantidadeLetras = titulo.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeLetras,'*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");
}

void AvaliarUmaBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Avaliar uma banda");
    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.Write($"Qual a nota que você deseja dar para a banda {nomeDaBanda}? ");
        int notaDaBanda = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBanda].Add(notaDaBanda);
        Console.WriteLine($"A nota {notaDaBanda} foi registrada com sucesso para a banda {nomeDaBanda}.");
        Thread.Sleep(1000);
        Console.Clear();
        
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"A banda {nomeDaBanda} não foi encontrada.");
        Console.WriteLine("Pressione uma tecla para voltar ao menu principal.");
        Console.ReadKey();
        Console.Clear();    
        
        ExibirOpcoesDoMenu();
        
    }
}


void ExibirMediaBanda(){

Console.Clear();

ExibirTituloDaOpcao("Exibir média da banda");

Console.Write("Digite o nome da banda que deseja ver a média: ");
string nomeDaBanda = Console.ReadLine()!;


if (bandasRegistradas.ContainsKey(nomeDaBanda))
{
    List<int> notasDaBanda = bandasRegistradas[nomeDaBanda];
    
    if (notasDaBanda.Count > 0)
    {
        Console.WriteLine($"A média da banda {nomeDaBanda} é: {notasDaBanda.Average():F2}");
        Thread.Sleep(3000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"A banda {nomeDaBanda} está registrada, mas não tem notas.");
        Thread.Sleep(3000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
}
else
{
    Console.WriteLine($"A banda {nomeDaBanda} não foi encontrada.");
    Console.WriteLine("Pressione uma tecla para voltar ao menu principal.");
    Console.ReadKey();
    Console.Clear();        
    ExibirOpcoesDoMenu();
}

}

ExibirOpcoesDoMenu();