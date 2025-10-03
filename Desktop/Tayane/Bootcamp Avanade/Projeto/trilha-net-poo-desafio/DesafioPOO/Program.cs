
using DesafioPOO.Models;

var aparelhos = new List<Smartphone>
{
     new Iphone("11990000", "14 Pro","490154203237518", 256),
     new Nokia ("11991111", "A025","356938035643809", 128),


};


bool opcoes = true;

while (opcoes)
{
 Console.Clear();
 Console.WriteLine("""
==== Sistema de Celulares ===
 1 - Listar os aparelhos cadastrados
 2 - Instalar App
 3 - Trocar Número
 0 - Sair

""");
 Console.Write("Digite uma opção: ");

    string op = Console.ReadLine();

    switch (op)
    {
        case "1":
            Listar(aparelhos);
            Pausar();
            break;

        case "2":
            InstalarApp(aparelhos);
            Pausar();
            break;

        case "3":
            TrocarNumero(aparelhos);
            Pausar();
            break;

        case "0":
            opcoes = false;
            break;

        default:
            Console.WriteLine("Opção inválida");
            Pausar();
            break;


    }
}

//---------- funções auxiliares -------------

static void Listar(List<Smartphone> aparelhos)
{
    for (int i = 0; i < aparelhos.Count; i++)
        Console.WriteLine($"{i + 1}) {aparelhos[i]} | Apps: {aparelhos[i].QuantidadeAppsInstalados}");

}

static void InstalarApp(List<Smartphone> aparelhos)
{
    Listar(aparelhos);
    int numero = LerNumeroLista("Selecione o aparelho que deseja ", aparelhos.Count);
    int i = numero - 1;
    string app = LerTexto("Nome do app: ");
    aparelhos[i].InstalarAplicativo(app);

}

static void TrocarNumero(List<Smartphone> aparelhos)
{
    Listar(aparelhos);
    Console.WriteLine();
    int  numero = LerNumeroLista("Selecione o aparelho que deseja trocar o número ", aparelhos.Count);
    int i = numero - 1;
    string n = LerTexto("Novo Número: ");
    aparelhos[i].AlterarNumero(n);
    Console.WriteLine("Número alterado");

}

static int LerNumeroLista(string prompt, int total)
{


   while (true)
    {
        Console.Write($"{prompt}: ");
         var s = Console.ReadLine()?.Trim();

        if (int.TryParse(s, out var n) && n >= 1 && n <= total)
            return n;

        Console.WriteLine($"Valor inválido. Digite um número entre 1 e {total}");
    }
}

static string LerTexto(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s))
            return s.Trim();

    }
}

static void Pausar()
{
    Console.WriteLine("Pressione Enter para continuar...");
    Console.ReadLine();
}

