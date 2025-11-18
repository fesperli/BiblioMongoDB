using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BiblioMongoDB.models
{
    public class Authors
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }
        public string Country { get; set; }
        public Authors(string name, string country)
        {
            Name = name;
            Country = country;
        }

        public void CriarAutor(string name, string country)
        {
            Console.WriteLine("Qual o nome do autor: ");
            name = Console.ReadLine();

            Console.WriteLine("Qual o país do autor: ");
            country = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"ID Autor: {Id}\nNome: {Name}\nPaís: {Country}\n";
        }
    }
}
