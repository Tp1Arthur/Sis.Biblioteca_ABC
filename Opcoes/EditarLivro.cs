using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis_Biblioteca_ABC;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class EditarLivro
    {
        public static void Executar(List<Livro> livros)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== Editar Livros ===\n");
            Console.ForegroundColor = ConsoleColor.White;

            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro registrado.");
                return;
            }

            foreach (Livro l in livros)
                Console.WriteLine($"{l.Id} - {l.Titulo} | {l.Autor} | Qtd: {l.Quantidade}");

            int id = Program.LerNumero("\nId do livro: ");
            Livro? livro = livros.Find(l => l.Id == id);

            if (livro == null)
            {
                Console.WriteLine("Livro não encontrado.");
                return;
            }

            Console.WriteLine("\n[1] Título  [2] Autor  [3] Quantidade  [4] Excluir  [0] Voltar");
            string opcao = Program.Ler("Opção: ");

            switch (opcao)
            {
                case "1":
                    string titulo = Program.Ler("Novo título: ");
                    if (titulo != "") livro.Titulo = titulo;
                    break;

                case "2":
                    string autor = Program.Ler("Novo autor: ");
                    if (autor != "") livro.Autor = autor;
                    break;

                case "3":
                    int quantidade;
                    do
                    {
                        quantidade = Program.LerNumero("Nova quantidade (1 a 20): ");
                    } while (quantidade < 1 || quantidade > 20);
                    livro.Quantidade = quantidade;
                    break;

                case "4":
                    if (Program.Ler("Excluir mesmo? (S/N): ").ToUpper() == "S")
                    {
                        livros.Remove(livro);
                        Console.WriteLine("Livro excluído!");
                    }
                    break;
            }
        }
    }
}
