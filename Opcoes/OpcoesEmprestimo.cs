using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis_Biblioteca_ABC;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class OpcoesEmprestimo
    {
        public static void Emprestar(List<Livro> livros, List<Aluno> alunos, List<Emprestimo> emprestimos)
        {
            Console.Clear();
            Console.WriteLine("=== Emprestar Livro ===\n");

            foreach (Aluno a in alunos)
                Console.WriteLine($"{a.Id} - {a.Nome}");
            int idAluno = Program.LerNumero("Id do aluno: ");
            Aluno? aluno = alunos.Find(a => a.Id == idAluno);

            if (aluno == null || !aluno.Ativo)
            {
                Console.WriteLine("Aluno não encontrado ou inativo.");
                return;
            }

            foreach (Livro l in livros)
                Console.WriteLine($"{l.Id} - {l.Titulo} | Qtd: {l.Quantidade}");
            int idLivro = Program.LerNumero("Id do livro: ");
            Livro? livro = livros.Find(l => l.Id == idLivro);

            if (livro == null || livro.Quantidade == 0)
            {
                Console.WriteLine("Livro não encontrado ou sem exemplares.");
                return;
            }

            livro.Quantidade--;
            livro.Disponivel = livro.Quantidade > 0;
            emprestimos.Add(new Emprestimo { Id = emprestimos.Count + 1, Aluno = aluno, Livro = livro });
            Console.WriteLine("Empréstimo registrado!");
        }

        public static void Devolver(List<Emprestimo> emprestimos)
        {
            Console.Clear();
            Console.WriteLine("=== Devolver Livro ===\n");

            foreach (Emprestimo e in emprestimos)
                if (!e.Devolvido)
                    Console.WriteLine($"{e.Id} - {e.Aluno.Nome} | {e.Livro.Titulo} | {e.Data:dd/MM/yyyy}");

            int id = Program.LerNumero("Id do empréstimo (0 volta): ");
            Emprestimo? emprestimo = emprestimos.Find(e => e.Id == id && !e.Devolvido);

            if (emprestimo == null)
            {
                Console.WriteLine("Nenhum empréstimo alterado.");
                return;
            }

            emprestimo.Devolvido = true;
            emprestimo.Livro.Quantidade++;
            emprestimo.Livro.Disponivel = true;
            Console.WriteLine("Livro devolvido!");
        }
    }
}
