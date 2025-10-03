namespace DesafioPOO.Models;

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;


public abstract class Smartphone
{

    //Ignora se as palavras forem maiusculas ou minusculas e elimina as duplicatas
    private readonly HashSet<string> _apps = new(StringComparer.OrdinalIgnoreCase);


    public string Numero { get; private set; }
    protected string Modelo { get; }
    protected string Imei { get; }
    protected int Memoria { get; }


    public Smartphone(string numero, string modelo, string imei, int memoria)
    {
 
        //Validação antes de criar o objeto
        if (string.IsNullOrWhiteSpace(numero)) throw new ArgumentException("Número inválido.", nameof(numero));
        if (string.IsNullOrWhiteSpace(modelo)) throw new ArgumentException("Modelo inválido.", nameof(modelo));
     
      var somenteDigitos = new string((imei ?? "").Where(char.IsDigit).ToArray());
    if (somenteDigitos.Length != 15)
        throw new ArgumentException("IMEI deve ter exatamente 15 dígitos numéricos.", nameof(imei));

        if (memoria <= 0) throw new ArgumentOutOfRangeException(nameof(memoria), "Memória deve ser > 0.");

        Numero = numero;
        Modelo = modelo;
        Imei = somenteDigitos;
        Memoria = memoria;

    }

    public void Ligar() => Console.WriteLine("Ligando...");
    public void ReceberLigacao() => Console.WriteLine("Recebendo ligação...");

    public void AlterarNumero(string novoNumero)
    {
        if (string.IsNullOrWhiteSpace(novoNumero))
            throw new ArgumentException("Número inválido.", nameof(novoNumero));

        Numero = novoNumero.Trim();
    }

    // Evita instalar app duas vezes
    protected bool RegistrarAppInstalado(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Informe o nome do aplicativo", nameof(nome));

        return _apps.Add(nome); //false se já existe
    }

    public int QuantidadeAppsInstalados => _apps.Count;

    // Consulta se o nome do aplicativo ja esta na coleção
    public bool TemApp(string nome) => _apps.Contains(nome);

    public abstract void InstalarAplicativo(string nomeApp);

    public override string ToString() => $"{GetType().Name} {Modelo} (IMEI {Imei})";

}
