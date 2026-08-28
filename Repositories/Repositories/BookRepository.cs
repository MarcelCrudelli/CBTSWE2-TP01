using System.Globalization;
using CBTSWE2_TP01.Models;

namespace CBTSWE2_TP01.Repositories;

public class BookRepository
{
    private readonly string _filePath;

    public BookRepository(string filePath = "livros.csv")
    {
        _filePath = filePath;
    }

    // Salva uma lista completa no CSV
    public void SalvarTodos(List<Book> livros)
    {
        var linhas = livros.Select(b =>
        {
            var autoresStr = string.Join("|", b.GetAuthors().Select(a => 
                $"{a.GetName()}:{a.GetEmail()}:{a.GetGender()}"));
            return $"{b.GetName()};{b.GetPrice().ToString(CultureInfo.InvariantCulture)};{b.GetQty()};{autoresStr}";
        });

        File.WriteAllLines(_filePath, linhas);
    }

    // Carrega TODOS os livros do arquivo CSV
    public List<Book> CarregarTodos(List<Book> fallback)
    {
        if (!File.Exists(_filePath))
        {
            SalvarTodos(fallback);
            return fallback;
        }

        var linhas = File.ReadAllLines(_filePath);
        if (linhas.Length == 0)
        {
            SalvarTodos(fallback);
            return fallback;
        }

        var livros = new List<Book>();

        foreach (var linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha)) continue;

            try
            {
                var partes = linha.Split(';');
                if (partes.Length < 4) continue;

                var nome = partes[0].Trim();
                var preco = double.Parse(partes[1].Trim(), CultureInfo.InvariantCulture);
                var qty = int.Parse(partes[2].Trim());

                var autoresRaw = partes[3].Split('|', StringSplitOptions.RemoveEmptyEntries);
                var autores = autoresRaw.Select(autorStr =>
                {
                    var dados = autorStr.Split(':');
                    return new Author(dados[0].Trim(), dados.Length > 1 ? dados[1].Trim() : "", dados.Length > 2 ? dados[2].Trim()[0] : 'u');
                }).ToArray();

                livros.Add(new Book(nome, autores, preco, qty));
            }
            catch
            {
                // Ignora linha corrompida e continua o parsing
            }
        }

        return livros.Count > 0 ? livros : fallback;
    }
}