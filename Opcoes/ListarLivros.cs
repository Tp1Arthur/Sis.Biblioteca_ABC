using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class ListarLivros
    {
        public static void Executar(List<Livro> livros)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== Listar Livros ===");
            Console.ForegroundColor = ConsoleColor.White;

            if (livros.Count == 0)
                Console.WriteLine("Nenhum livro registrado.");

            foreach (Livro l in livros)
                Console.WriteLine($"{l.Id} - {l.Titulo} | {l.Autor} | {l.AnoPublicacao} | Qtd: {l.Quantidade}");
        }
    }
}
