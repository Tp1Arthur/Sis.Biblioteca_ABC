using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sis.Biblioteca_ABC.Models;

namespace Sis.Biblioteca_ABC.Opcoes
{
    internal static class Arquivo
    {
        const string Caminho = "biblioteca.json";

        static readonly JsonSerializerOptions opcoes = new()
        {
            WriteIndented = true,                             // arquivo legível
            ReferenceHandler = ReferenceHandler.Preserve      // mantém as ligações
        };

        public static Dados Carregar()
        {
            if (!File.Exists(Caminho))
                return new Dados();   // primeira execução

            string texto = File.ReadAllText(Caminho);
            return JsonSerializer.Deserialize<Dados>(texto, opcoes) ?? new Dados();
        }

        public static void Salvar(Dados dados)
        {
            File.WriteAllText(Caminho, JsonSerializer.Serialize(dados, opcoes));
        }
    }
}
