using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BiblioMongoDB.models
{
    public class Books
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Title { get; set; }
        public string AuthorId { get; set; }
        public int Year { get; set; }
        
        public Books(string title, string authorId, int year)
        {
            Title = title;
            AuthorId = authorId;
            Year = year;
        }

        public override string ToString()
        {
            return $"Id Livro: {Id}\nTitulo: {Title}\nID do autor: {AuthorId}\n";
        }
    }
}
