using BookStoreApi.Models;

namespace BookStoreApi.Data
{
    public static class BookRepository
    {
        public static List<Book> Books = new()
    {
        new Book { Id = 1, Title = "Clean Code C#" },
        new Book { Id = 2, Title = "HTML and CSS" },
        new Book { Id = 3, Title = "JavaScript" },
        new Book { Id = 4, Title = "Programming is easy" },
        new Book { Id = 5, Title = "React with TypeScript" }
    };
    }
}
