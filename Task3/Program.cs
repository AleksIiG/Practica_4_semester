using System.Text.Json;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Author author = new Author("Allan");
            Book book = new Book("papa");
            author.Books.Add(book);
            author.Books.Add(book);
            author.Books.Add(book);

            var json = JsonSerializer.Serialize(author);
            Console.WriteLine(json);
        }
    }
}
