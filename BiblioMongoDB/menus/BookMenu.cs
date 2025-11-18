using BiblioMongoDB.models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiblioMongoDB.menus
{
    public class BookMenu
    {
        private readonly IMongoCollection<Books> _books;
        private readonly AuthorMenu _authorMenu;
    public BookMenu()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("BiblioDB");

            _books = database.GetCollection<Books>("Books");
            _authorMenu = new AuthorMenu();
        }
        public async Task ShowAuthors()
        {
            var authors = await _authorMenu.SearchAuthor();
            Console.WriteLine();
        }
    public async Task AddBook()
        {
            await ShowAuthors();

            Console.WriteLine("Título do livro: ");
            var title = Console.ReadLine();

            Console.WriteLine("ID do autor: ");
            var authorId = Console.ReadLine();

            Console.WriteLine("Ano do livro: ");
            int yearbook = int.Parse(Console.ReadLine());

            await _books.InsertOneAsync(new Books(title, authorId, yearbook));
        }
    public async Task <Books> SearchBooks ()
        {
            Console.WriteLine("Fale o nome do livro desejado: ");
            var title = Console.ReadLine();

            var search = await _books.FindAsync(x => x.Title == title);

            var books = await search.FirstOrDefaultAsync();

            Console.WriteLine(books);

            return books;
        }
        public async Task<List<Books>> ListBooks()
        {
            var list = await _books.FindAsync(_ => true);
            var books = await list.ToListAsync();

            Console.WriteLine("Livros: ");

            foreach (var book in books)
            {
                var author = await _authorMenu.SearchAuthor();
                Console.WriteLine(book);
            }

            return books;
        }
        public async Task UpdateBook()
        {
            Console.WriteLine("Insira o nome do livro novo: ");
            var title = Console.ReadLine()!;

            var list = await _books.FindAsync(_ => true);
            var books = await list.FirstOrDefaultAsync();

            if (books == null)
            {
                Console.WriteLine("livro nao encontrado");
                return;
            }
            Console.WriteLine("Insira o novo nome do livro: ");
            var newtitle = Console.ReadLine()!;

            await _books.UpdateOneAsync(x => x.Title == title, Builders<Books>.Update.Set(x => x.Title, newtitle));

            Console.WriteLine("Livro atualizado");
        }
        public async Task DeleteBook()
        {
            Console.WriteLine("Insira o nome do livro a ser deletado: ");
            var title = Console.ReadLine()!;

            var books = await _books.FindAsync(x => x.Title == title);
            var book = await books.FirstOrDefaultAsync();

            if (book == null)
            {
                Console.WriteLine("livro nao encontrado");
                return;
            }

            await _books.DeleteOneAsync(x => x.Title == title);
            Console.WriteLine("Livro deletado");
        }
        public async Task ShowBookMenu()
        {
            int num = 0;

            Console.WriteLine("Menu Livro");

            do
            {
                Console.WriteLine("1 - Adicionar livro");
                Console.WriteLine("2 - Buscar livro");
                Console.WriteLine("3 - Listar livros");
                Console.WriteLine("4 - Atualizar livro");
                Console.WriteLine("5 - Deletar livro");
                Console.WriteLine("6 - Voltar para o menu principal");
                num = int.Parse(Console.ReadLine());

                switch (num)
                {
                    case 1:
                        await AddBook();
                        break;
                    case 2:
                        await SearchBooks();
                        break;
                    case 3:
                        await ListBooks();
                        break;
                    case 4:
                        await UpdateBook();
                        break;
                    case 5:
                        await DeleteBook();
                        break;
                    case 6:
                        Console.WriteLine("Voltando...");
                        break;
                    default:
                        Console.WriteLine("Opcao invalida");
                        break;
                }
            } while (num != 6);
        }
    }
}
