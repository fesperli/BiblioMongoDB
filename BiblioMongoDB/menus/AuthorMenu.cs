using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using BiblioMongoDB.models;
using System.Reflection;

namespace BiblioMongoDB.menus
{
    public class AuthorMenu
    {
        private readonly IMongoCollection<Authors> _authors;

        public AuthorMenu()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("BiblioDB");
            _authors = database.GetCollection<Authors>("Authors");
        }

        public async Task AddAuthor()
        {
            Console.WriteLine("Nome do autor: ");
            var name = Console.ReadLine();

            Console.WriteLine("País do autor: ");
            var country = Console.ReadLine();

            await _authors.InsertOneAsync(new Authors(name, country));
            Console.WriteLine("Autor criado!");
        }
        public async Task<Authors> SearchAuthor()
        {
            Console.WriteLine("Fale o nome do autor desejado: ");
            var name = Console.ReadLine();

            var search = await _authors.FindAsync(x => x.Name == name);

            var author = await search.FirstOrDefaultAsync();

            Console.WriteLine(author);

            return author;
        }
        public async Task<List<Authors>> ListAuthor()
        {
            var list = await _authors.FindAsync(_ => true);
            var authors = await list.ToListAsync();

            Console.WriteLine("Autores: ");

            foreach (var author in authors)
            {
                Console.WriteLine(author);
            }

            return authors;
        }

        public async Task UpdateAuthor()
        {
            Console.WriteLine("Insira o nome do autor novo: ");
            var name = Console.ReadLine()!;

            var list = await _authors.FindAsync(_ => true);
            var author = await list.FirstOrDefaultAsync();

            if (author == null)
            {
                Console.WriteLine("autor nao encontrado");
                return;
            }
            Console.WriteLine("Insira o pais do autor novo: ");
            var countryname = Console.ReadLine()!;

            await _authors.UpdateOneAsync(x => x.Name == name, Builders<Authors>.Update.Set(x => x.Country, countryname));

            Console.WriteLine("Autor atualizado");
        }
        public async Task DeleteAuthor()
        {
            Console.WriteLine("Insira o nome do autor que quer deletar: ");
            var name = Console.ReadLine()!;

            var search = await _authors.FindAsync(x => x.Name == name);
            var author = await search.FirstOrDefaultAsync();

            if (author == null)
            {
                Console.WriteLine("autor nao encontrado");
                return;
            }
            else
            {
                Console.WriteLine($"Autor: {author.Name} deletado com sucesso");
                await _authors.DeleteOneAsync(x => x.Name == name);
            }
        }

        public async Task ShowAuthorMenu()
        {
            int num = 0;

            Console.WriteLine("Menu Autor");

            do
            {
                Console.WriteLine("1 - Adicionar autor");
                Console.WriteLine("2 - Buscar autor");
                Console.WriteLine("3 - Listar autores");
                Console.WriteLine("4 - Atualizar autor");
                Console.WriteLine("5 - Deletar autor");
                Console.WriteLine("6 - Voltar para o menu principal");
                num = int.Parse(Console.ReadLine());

                switch (num)
                {
                    case 1:
                        await AddAuthor();
                        break;
                    case 2:
                        await SearchAuthor();
                        break;
                    case 3:
                        await ListAuthor();
                        break;
                    case 4:
                        await UpdateAuthor();
                        break;
                    case 5:
                        await DeleteAuthor();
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

