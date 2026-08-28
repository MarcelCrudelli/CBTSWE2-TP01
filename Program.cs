using CBTSWE2_TP01.Models;
using CBTSWE2_TP01.Repositories;

Console.WriteLine("=================================================================");
Console.WriteLine("  IFSP CUBATÃO - ADS - CBTSWE2 - TP 01 (COM PESQUISA)");
Console.WriteLine("=================================================================\n");

// 1. Criando uma base com vários livros conhecidos da nossa área
var baseInicial = new List<Book>
{
    new Book(
        "Refactoring: Improving the Design of Existing Code",
        new Author[] { new Author("Martin Fowler", "martin@fowler.com", 'm'), new Author("Kent Beck", "kent@beck.com", 'm') },
        189.90, 15
    ),
    new Book(
        "Design Patterns: Elements of Reusable Object-Oriented Software",
        new Author[] { 
            new Author("Erich Gamma", "erich@gof.com", 'm'),
            new Author("Richard Helm", "richard@gof.com", 'm'),
            new Author("Ralph Johnson", "ralph@gof.com", 'm'),
            new Author("John Vlissides", "john@gof.com", 'm')
        },
        249.90, 8
    ),
    new Book(
        "Clean Architecture",
        new Author[] { new Author("Robert C. Martin", "unclebob@cleancoder.com", 'm') },
        145.00, 20
    )
};

var repo = new BookRepository("livros.csv");
List<Book> listaLivros = repo.CarregarTodos(baseInicial);

// Livro principal para manter 100% de compatibilidade com os testes do UML (Item 1-C)
var livroPrincipal = listaLivros.First();

Console.WriteLine("--- DEMONSTRAÇÃO DOS MÉTODOS (Item 1-C) ---");
Console.WriteLine($"• Nome:             {livroPrincipal.GetName()}");
Console.WriteLine($"• Preço Original:   R$ {livroPrincipal.GetPrice():F2}");
Console.WriteLine($"• Nomes de Autores: {livroPrincipal.GetAuthorNames()}");
Console.WriteLine($"• ToString():       {livroPrincipal}");

// 2. Subindo o Web Host Kestrel (Item 2-A)
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// --- ROTAS BÁSICAS DO ENUNCIADO (Item 2-B) ---
app.MapGet("/livro/nome", () => livroPrincipal.GetName());
app.MapGet("/livro/tostring", () => livroPrincipal.ToString());
app.MapGet("/livro/autores", () => livroPrincipal.GetAuthorNames());

// --- ROTAS AVANÇADAS DE PESQUISA (O que os colegas implementaram) ---

// 1. Retorna todos os livros cadastrados no CSV
app.MapGet("/livros", () => listaLivros.Select(l => l.ToString()));

// 2. Pesquisa de livros por Título ou por Autor via Query String: /livro/pesquisar?termo=Clean
app.MapGet("/livro/pesquisar", (string? termo) =>
{
    if (string.IsNullOrWhiteSpace(termo))
        return Results.BadRequest("Informe um termo de busca. Exemplo: /livro/pesquisar?termo=Design");

    var resultados = listaLivros.Where(l => 
        l.GetName().Contains(termo, StringComparison.OrdinalIgnoreCase) ||
        l.GetAuthorNames().Contains(termo, StringComparison.OrdinalIgnoreCase)
    ).ToList();

    if (!resultados.Any())
        return Results.NotFound($"Nenhum livro encontrado com o termo '{termo}'.");

    return Results.Ok(resultados.Select(r => new {
        Titulo = r.GetName(),
        Preco = r.GetPrice(),
        Estoque = r.GetQty(),
        Autores = r.GetAuthorNames(),
        Representacao = r.ToString()
    }));
});

// 3. Página HTML com catálogo completo e barra de busca visual (Item 2-B4 turbinado)
app.MapGet("/livro/ApresentarLivro", (string? termo) =>
{
    var filtrados = string.IsNullOrWhiteSpace(termo) 
        ? listaLivros 
        : listaLivros.Where(l => 
            l.GetName().Contains(termo, StringComparison.OrdinalIgnoreCase) || 
            l.GetAuthorNames().Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();

    var cardsHtml = string.Join("", filtrados.Select(l =>
    {
        var autoresLi = string.Join("", l.GetAuthors().Select(a => 
            $"<li><strong>{a.GetName()}</strong> &lt;{a.GetEmail()}&gt; (Gênero: {a.GetGender()})</li>"));

        return $@"
        <div style='background: white; border-radius: 8px; padding: 20px; margin-bottom: 20px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); border-left: 5px solid #0d6efd;'>
            <h2 style='margin-top: 0; color: #0d6efd;'>📖 {l.GetName()}</h2>
            <p><strong>Preço:</strong> R$ {l.GetPrice():F2} | <strong>Estoque:</strong> <span style='background: #198754; color: white; padding: 2px 6px; border-radius: 4px;'>{l.GetQty()} un</span></p>
            <h4 style='margin-bottom: 5px;'>Autores:</h4>
            <ul>{autoresLi}</ul>
            <small style='color: #666;'><code>{l}</code></small>
        </div>";
    }));

    var html = $@"
    <!DOCTYPE html>
    <html lang='pt-BR'>
    <head>
        <meta charset='UTF-8'>
        <title>Catálogo e Pesquisa de Livros - IFSP</title>
        <style>
            body {{ font-family: 'Segoe UI', Tahoma, sans-serif; background-color: #f4f6f9; margin: 0; padding: 30px 20px; color: #333; }}
            .container {{ max-width: 750px; margin: 0 auto; }}
            .search-box {{ background: white; padding: 15px; border-radius: 8px; margin-bottom: 25px; box-shadow: 0 2px 4px rgba(0,0,0,0.08); display: flex; gap: 10px; }}
            input[type='text'] {{ flex: 1; padding: 10px; border: 1px solid #ccc; border-radius: 4px; font-size: 15px; }}
            button {{ background: #0d6efd; color: white; border: none; padding: 10px 20px; border-radius: 4px; cursor: pointer; font-weight: bold; }}
            button:hover {{ background: #0b5ed7; }}
        </style>
    </head>
    <body>
        <div class='container'>
            <h1>📚 Catálogo de Livros - CBTSWE2</h1>
            <form class='search-box' method='GET' action='/livro/ApresentarLivro'>
                <input type='text' name='termo' placeholder='Pesquise por título ou autor...' value='{termo}' />
                <button type='submit'>Pesquisar</button>
            </form>
            {cardsHtml}
        </div>
    </body>
    </html>";

    return Results.Content(html, "text/html", System.Text.Encoding.UTF8);
});

app.Run();