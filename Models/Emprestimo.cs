using System;

namespace Sis.Biblioteca_ABC.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public Aluno Aluno { get; set; } = null!;   // preenchido ao criar
        public Livro Livro { get; set; } = null!;
        public DateTime Data { get; set; } = DateTime.Now;
        public bool Devolvido { get; set; }
    }
}
