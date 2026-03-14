using System;
using lista03.Model;

namespace lista03
{
    class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro
            {
                Titulo = "Dom Casmurro",
                Autor = "Machado de Assis",
                Edicao = 1,
                Disponivel = true
            };

            Console.WriteLine("Livro cadastrado:");
            Console.WriteLine($"Título: {livro.Titulo}");
            Console.WriteLine($"Autor: {livro.Autor}");
            Console.WriteLine($"Edição: {livro.Edicao}");
            Console.WriteLine($"Disponível: {livro.Disponivel}");
        }
    }
}
