using System;
using System.Collections.Generic;
using Sis.Biblioteca_ABC.Models;
using Sis_Biblioteca_ABC;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class EditarAlunos
    {
        public static void Executar(List<Aluno> alunos, List<Emprestimo> emprestimos)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== Editar Alunos ===\n");
            Console.ForegroundColor = ConsoleColor.White;

            if (alunos.Count == 0)
            {
                Console.WriteLine("Nenhum aluno registrado.");
                return;
            }

            foreach (Aluno a in alunos)
            {
                string situacao = a.Ativo ? "Ativo" : "Inativo";
                Console.WriteLine($"{a.Id} - {a.Nome} | {a.Matricula} | {a.Turma} | {a.Telefone} | {situacao}");
            }

            int id = Program.LerNumero("\nId do aluno: ");
            Aluno? aluno = alunos.Find(a => a.Id == id);

            if (aluno == null)
            {
                Console.WriteLine("Aluno não encontrado.");
                return;
            }

            Console.WriteLine("\n[1] Nome  [2] Matrícula  [3] Turma  [4] Telefone");
            Console.WriteLine("[5] Ativar/Desativar  [6] Excluir  [0] Voltar");
            string opcao = Program.Ler("Opção: ");

            switch (opcao)
            {
                case "1":
                    string nome = Program.Ler("Novo nome: ");
                    if (nome != "") aluno.Nome = nome;
                    break;

                case "2":
                    string matricula = Program.Ler("Nova matrícula: ");
                    if (matricula != "") aluno.Matricula = matricula;
                    break;

                case "3":
                    string turma = Program.Ler("Nova turma: ");
                    if (turma != "") aluno.Turma = turma;
                    break;

                case "4":
                    string telefone = Program.Ler("Novo telefone: ");
                    if (telefone != "") aluno.Telefone = telefone;
                    break;

                case "5":
                    aluno.Ativo = !aluno.Ativo;
                    Console.WriteLine(aluno.Ativo ? "Aluno ativado!" : "Aluno desativado!");
                    break;

                case "6":
                    if (emprestimos.Exists(e => e.Aluno == aluno && !e.Devolvido))
                    {
                        Console.WriteLine("Este aluno tem empréstimo pendente.");
                        break;
                    }

                    if (Program.Ler("Excluir mesmo? (S/N): ").ToUpper() == "S")
                    {
                        alunos.Remove(aluno);
                        Console.WriteLine("Aluno excluído!");
                    }
                    break;
            }
        }
    }
}
