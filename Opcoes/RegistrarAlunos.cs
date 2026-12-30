using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis_Biblioteca_ABC;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class RegistrarAlunos
    {
        public static void Executar(List<Aluno> alunos)
        {
            char resposta;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== Registrar Alunos ===");
                Console.ForegroundColor = ConsoleColor.White;

                Aluno aluno = new Aluno();
                aluno.Id = alunos.Count + 1;
                aluno.Nome = Program.Ler("Nome do Aluno: ");
                aluno.Matricula = Program.Ler("Matrícula do Aluno: ");
                aluno.Turma = Program.Ler("Turma: ");
                aluno.Telefone = Program.Ler("Telefone: ");

                alunos.Add(aluno);
                Console.WriteLine("\nAluno registrado!");

                Console.Write("\nDeseja continuar? (S/N): ");
                resposta = char.ToUpper(Console.ReadKey(true).KeyChar);
            } while (resposta == 'S');
        }
    }
}
