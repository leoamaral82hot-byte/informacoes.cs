// #programa em c# que peça o nome, idade, altura, nacionalidade
// mostre na tela uma frase ultilizando todos os dados coletados

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite seu nome: ");
        string nome = Console.ReadLine();
        Console.WriteLine("Digite sua idade: ");
        int idade = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite sua altura: ");
        double altura = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite sua nacionalidade: ");
        string nacionalidade = Console.ReadLine();
        Console.WriteLine($"Nome: {nome}, Idade: {idade}, Altura: {altura}, Nacionalidade: {nacionalidade}.");
    
    }
}
