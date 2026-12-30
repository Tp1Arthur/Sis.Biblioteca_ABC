using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis.Biblioteca_ABC.Opcoes;


namespace Sis_Biblioteca_ABC
{
    internal class Program
    {
        static List<Livro> livros = new List<Livro>();

        static void Main(string[] args)
        {
            ConsoleKeyInfo tecla;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=============================");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("        BIBLIOTECA ABC        ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=============================");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[1]. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Registrar Livro");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[2]. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Editar Livros");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[3]. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Listar Livros");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[4]. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Registrar Alunos");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[5]. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Editar Alunos");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[6]. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Sair do Sistema");

                tecla = Console.ReadKey(true);

                switch (tecla.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        {
                            RegistrarLivro.Executar(livros);
                            Console.ReadKey(true);
                            break;
                        }

                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        {
                            EditarLivro.Executar(livros);
                            Console.ReadKey(true);
                            break;
                        }

                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("=== Listar Livros ===");
                            Console.ForegroundColor = ConsoleColor.White;

                            Console.ReadKey(true);
                            break;
                        }

                    case ConsoleKey.D4:
                    case ConsoleKey.NumPad4:
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("=== Registrar Alunos ===");
                            Console.ForegroundColor = ConsoleColor.White;
                            
                            Console.ReadKey(true);
                            break;
                        }

                    case ConsoleKey.D5:
                    case ConsoleKey.NumPad5:
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("=== Editar Alunos ===");
                            Console.ForegroundColor = ConsoleColor.White;

                            Console.ReadKey(true);
                            break;
                        }

                    case ConsoleKey.D6:
                    case ConsoleKey.NumPad6:
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("=== Sair ===");
                            Console.ForegroundColor = ConsoleColor.White;

                            Console.WriteLine("\nEncerrando o sistema...");

                            break;
                        }

                    default:
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("ERRO!!!");
                            Console.ForegroundColor = ConsoleColor.White;

                            Console.WriteLine("\nOpção inválida!");
                            Console.WriteLine("Pressione qualquer tecla para continuar...");

                            Console.ReadKey(true);
                            break;
                        }
                }

            } while (tecla.Key != ConsoleKey.D6 &&
                     tecla.Key != ConsoleKey.NumPad6);

            Console.ResetColor();
        }

        internal static string Ler(string pergunta)
        {
            Console.Write(pergunta);
            return Console.ReadLine() ?? "";
        }

        internal static int LerNumero(string pergunta)
        {
            int numero;
            while (!int.TryParse(Ler(pergunta), out numero))
                Console.WriteLine("Digite um número.");
            return numero;
        }
    }
}
