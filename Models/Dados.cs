using System.Collections.Generic;

namespace Sis.Biblioteca_ABC.Models
{
    public class Dados
    {
        public List<Livro> Livros { get; set; } = new();
        public List<Aluno> Alunos { get; set; } = new();
        public List<Emprestimo> Emprestimos { get; set; } = new();
    }
}
