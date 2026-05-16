namespace Activity5.Models.Entities
{
    public class BlogPost
    {
        public Guid Id { get; set; } 
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
    }
}
