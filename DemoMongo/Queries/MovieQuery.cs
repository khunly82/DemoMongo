using System.ComponentModel.DataAnnotations;

namespace DemoMongo.Queries
{
    public class MovieQuery
    {
        public int? ScoreMin { get; set; }
        public int? ScoreMax { get; set; }
        public string? Search { get; set; }
        public int Offest { get; set; } = 0;

        [Range(5, 100)]
        public int Limit { get; set; } = 20;
    }
}
