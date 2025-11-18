using BiblioMongoDB.menus;
using BiblioMongoDB.models;
using MongoDB.Driver;

var client = new MongoClient("mongodb://localhost:27017");
var db = client.GetDatabase("LibraryDB");

var authors = db.GetCollection<Authors>("Authors");
var books = db.GetCollection<Books>("Books");

BookMenu book = new BookMenu();
AuthorMenu menu = new AuthorMenu();

int num = 0;

do
{
    Console.WriteLine("Menus");
    Console.WriteLine("1 - Autor Menu");
    Console.WriteLine("2 - Livro Menu");
    Console.WriteLine("3 - Sair");
    num = int.Parse(Console.ReadLine());

    switch (num)
    {
        case 1:
            await menu.ShowAuthorMenu();
            break;
        case 2:
            await book.ShowBookMenu();
            break;
        case 3:
            Console.WriteLine("Saindo");
            break;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }
} while (num != 3);
