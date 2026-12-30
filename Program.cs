using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis.Biblioteca_ABC.Opcoes;

namespace Sis_Biblioteca_ABC
{
    internal class Program
    {
        static Dados dados = Arquivo.Carregar();
        static List<Livro> livros = dados.Livros;
        static List<Aluno> alunos = dados.Alunos;
        static List<Emprestimo> emprestimos = dados.Emprestimos;

        static void Main(string[] args)
        {
            char opcao;

            do
            {
                MostrarMenu();
                opcao = Console.ReadKey(true).KeyChar;

                switch (opcao)
                {
                    case '1': RegistrarLivro.Executar(livros); break;
                    case '2': EditarLivro.Executar(livros, emprestimos); break;
                    case '3': ListarLivros.Executar(livros); break;
                    case '4': RegistrarAlunos.Executar(alunos); break;
                    case '5': EditarAlunos.Executar(alunos, emprestimos); break;
                    case '6': OpcoesEmprestimo.Emprestar(livros, alunos, emprestimos); break;
                    case '7': OpcoesEmprestimo.Devolver(emprestimos); break;
                    case '0': Console.WriteLine("\nEncerrando o sistema..."); break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nOpção inválida!");
                        break;
                }

                Arquivo.Salvar(dados);

                if (opcao != '0')
                    Pausar();

            } while (opcao != '0');

            Console.ResetColor();
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║        BIBLIOTECA ABC        ║");
            Console.WriteLine("╚══════════════════════════════╝");

            Secao("LIVROS");
            Item('1', "Registrar livro");
            Item('2', "Editar ou excluir livro");
            Item('3', "Listar livros");

            Secao("ALUNOS");
            Item('4', "Registrar aluno");
            Item('5', "Editar ou excluir aluno");

            Secao("EMPRÉSTIMOS");
            Item('6', "Emprestar livro");
            Item('7', "Devolver livro");

            Console.WriteLine();
            Item('0', "Sair");

            int abertos = emprestimos.FindAll(e => !e.Devolvido).Count;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\nLivros: {livros.Count} | Alunos: {alunos.Count} | Emprestados: {abertos}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Secao(string nome)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n {nome}");
        }

        static void Item(char numero, string texto)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"  [{numero}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(texto);
        }

        static void Pausar()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey(true);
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
