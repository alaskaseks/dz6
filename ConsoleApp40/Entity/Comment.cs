namespace ConsoleApp40.Entity
{
    public class Comment
    {
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Likes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public override string ToString() =>
            $"[{Id}] {Text} | likes: {Likes} | user id: {UserId} | post id: {PostId}";
    }
}