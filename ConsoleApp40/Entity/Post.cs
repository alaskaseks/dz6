namespace ConsoleApp40.Entity
{
    public class Post
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Likes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public override string ToString() =>
            $"[{Id}] {Title} | likes: {Likes} | user id: {UserId} | created: {CreatedAt:dd.MM.yyyy}";
    }
}