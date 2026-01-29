using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DemoMongo.Data.Entities
{
    public class Movie
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; init; }

        [BsonElement("title")]
        public required string Title { get; set; }
        [BsonElement("year")]
        public int Year { get; set; }
        [BsonElement("actors")]
        public List<string> Actors { get; set; }

        [BsonElement("genre")]
        public List<string> Genres { get; set; }

        [BsonElement("score")]
        public double Score { get; set; }
    }
}
