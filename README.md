<div align="center">

<img src="https://capsule-render.vercel.app/api?type=waving&color=0:1e3a8a,100:10b981&height=200&section=header&text=Biblioteca%20ABC&fontSize=55&fontColor=ffffff&animation=fadeIn" width="100%" alt="Biblioteca ABC"/>

### Livros, alunos e empréstimos, tudo pelo terminal

![Versão](https://img.shields.io/badge/versão-1.0.0-10b981?style=flat-square)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Persistência](https://img.shields.io/badge/dados-JSON-1e3a8a?style=flat-square)

**[Visão geral](#-visão-geral)** · **[Instalação](#-instalação)** · **[Guia de uso](#-guia-de-uso)** · **[Por dentro](#-por-dentro-do-código)** · **[Roadmap](#-roadmap)**

</div>

<br>

## 🎯 Visão geral

A **Biblioteca ABC** é uma aplicação de console que controla o acervo, os alunos e a circulação de livros. Ela responde a três perguntas do dia a dia de uma biblioteca:

> 📕 **O que temos?** · 🎓 **Quem pode pegar?** · 🔄 **O que está emprestado?**

## 🖥️ Menu principal

| Tecla | Opção | O que faz |
|:---:|---|---|
| `1` | Registrar Livro | Cadastra um ou vários livros em sequência |
| `2` | Editar Livros | Altera título, autor ou quantidade, ou exclui |
| `3` | Listar Livros | Mostra o acervo |
| `4` | Registrar Alunos | Cadastra um ou vários alunos em sequência |
| `5` | Editar Alunos | Altera dados, ativa, desativa ou exclui |
| `6` | Sair | Encerra o sistema |
| `7` | Emprestar Livro | Liga um aluno a um livro |
| `8` | Devolver Livro | Encerra um empréstimo aberto |

> [!TIP]
> No menu, basta apertar o número. Não precisa de Enter.

## 🚀 Instalação

Você precisa do [.NET SDK](https://dotnet.microsoft.com/download) e do [Git](https://git-scm.com/).

```bash
git clone https://github.com/Tp1Arthur/Sis.Biblioteca_ABC.git
cd Sis.Biblioteca_ABC
dotnet run
```

## 📘 Guia de uso

<details open>
<summary><b>1️⃣ Cadastrar livros e alunos</b></summary>
<br>

| Cadastro | Dados pedidos |
|---|---|
| Livro | Título, autor, ano e quantidade (1 a 20) |
| Aluno | Nome, matrícula, turma e telefone |

Ao final de cada cadastro, responda `S` para continuar ou `N` para parar.

</details>

<details>
<summary><b>2️⃣ Emprestar um livro</b></summary>
<br>

```text
=== Emprestar Livro ===

1 - Ana Souza
Id do aluno: 1
1 - Dom Casmurro | Qtd: 5
Id do livro: 1
Empréstimo registrado!
```

</details>

<details>
<summary><b>3️⃣ Devolver um livro</b></summary>
<br>

```text
=== Devolver Livro ===

1 - Ana Souza | Dom Casmurro | 30/12/2026
Id do empréstimo (0 volta): 1
Livro devolvido!
```

</details>

## 🔄 Ciclo do empréstimo

```mermaid
flowchart TD
    A([Emprestar]) --> B{Aluno existe<br>e está ativo?}
    B -- Não --> X([Recusado])
    B -- Sim --> C{Livro existe<br>e tem exemplar?}
    C -- Não --> X
    C -- Sim --> D[Quantidade - 1<br>Data registrada]
    D --> E([Devolver])
    E --> F[Quantidade + 1<br>Marcado como devolvido]
```

## 🛡️ Regras de negócio

> [!IMPORTANT]
> - Aluno **inativo** não pega livro emprestado.
> - Livro **sem exemplares** não pode ser emprestado.
> - Livro ou aluno com **empréstimo pendente** não pode ser excluído.

## 🧩 Por dentro do código

```mermaid
classDiagram
    class Livro {
        int Id
        string Titulo
        string Autor
        int AnoPublicacao
        int Quantidade
        bool Disponivel
    }
    class Aluno {
        int Id
        string Nome
        string Matricula
        string Turma
        string Telefone
        bool Ativo
    }
    class Emprestimo {
        int Id
        DateTime Data
        bool Devolvido
    }
    Aluno "1" --> "0..*" Emprestimo : faz
    Livro "1" --> "0..*" Emprestimo : aparece em
```

| Camada | Responsabilidade |
|---|---|
| `Program.cs` | Menu, listas e leitura do teclado |
| `Models/` | Define o que é um livro, um aluno e um empréstimo |
| `Opcoes/` | Executa cada ação do menu e grava os dados |

### 💾 Como os dados são salvos

Ao abrir, o sistema carrega o `biblioteca.json`. Depois de cada opção do menu, ele grava o arquivo novamente. As ligações entre empréstimo, aluno e livro são preservadas com `ReferenceHandler.Preserve`.

> [!NOTE]
> O arquivo fica fora do Git. Para começar do zero, apague o `biblioteca.json`.


---

<div align="center">

**Arthur Ricardo** · Estudante de ADS no IFRO

[![GitHub](https://img.shields.io/badge/GitHub-Tp1Arthur-181717?style=flat-square&logo=github)](https://github.com/Tp1Arthur)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-arthur--ricardo--silva-0A66C2?style=flat-square)](https://www.linkedin.com/in/arthur-ricardo-silva)

<img src="https://capsule-render.vercel.app/api?type=waving&color=0:1e3a8a,100:10b981&height=100&section=footer" width="100%" alt=""/>

</div>
