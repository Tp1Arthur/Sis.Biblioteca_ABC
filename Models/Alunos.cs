namespace Sis.Biblioteca_ABC.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Matricula { get; set; } = "";
        public string Turma { get; set; } = "";
        public string Telefone { get; set; } = "";
        public bool Ativo { get; set; } = true;
    }
}
