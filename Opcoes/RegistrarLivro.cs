using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis_Biblioteca_ABC;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class RegistrarLivro
    {
        public static void Executar(List<Livro> livros)
        {
            char resposta;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== Registrar Livro ===\n\n");
                Console.ForegroundColor = ConsoleColor.White;

                Livro livro = new Livro();
                livro.Id = livros.Count + 1;
                livro.Titulo = Program.Ler("Título do Livro: ");
                livro.Autor = Program.Ler("Autor do Livro: ");
                livro.AnoPublicacao = Program.LerNumero("Ano da Publicação: ");

                do
                {
                    livro.Quantidade = Program.LerNumero("Quantidade (máximo 20): ");
                } while (livro.Quantidade < 1 || livro.Quantidade > 20);

                livros.Add(livro);
                Console.WriteLine("\nLivro registrado!");

                Console.Write("\nDeseja continuar? (S/N): ");
                resposta = char.ToUpper(Console.ReadKey(true).KeyChar);
            } while (resposta != 'N');
        }
    }
}
