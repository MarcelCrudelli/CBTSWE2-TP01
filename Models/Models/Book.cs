using System.Globalization;

namespace CBTSWE2_TP01.Models;

public class Book
{
    private string name;
    private Author[] authors;
    private double price;
    private int qty = 0;

    public Book(string name, Author[] authors, double price)
    {
        this.name = name;
        this.authors = authors ?? Array.Empty<Author>();
        this.price = price;
        this.qty = 0;
    }

    public Book(string name, Author[] authors, double price, int qty)
    {
        this.name = name;
        this.authors = authors ?? Array.Empty<Author>();
        this.price = price;
        this.qty = qty;
    }

    public string GetName() => name;
    public Author[] GetAuthors() => authors;
    public double GetPrice() => price;
    public void SetPrice(double price) => this.price = price;
    public int GetQty() => qty;
    public void SetQty(int qty) => this.qty = qty;

    public override string ToString()
    {
        var authorsFormatted = string.Join(",", authors.Select(a => a.ToString()));
        return $"Book[name={name},authors={{{authorsFormatted}}},price={price.ToString("F2", CultureInfo.InvariantCulture)},qty={qty}]";
    }

    public string GetAuthorNames()
    {
        return string.Join(", ", authors.Select(a => a.GetName()));
    }
}