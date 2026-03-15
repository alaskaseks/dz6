using ConsoleApp40.Entity;
using ConsoleApp40.Repository;
using Dapper;
using System.Data;

namespace ConsoleApp40.Repository
{
    public class CommentRepository(IDbConnection db) : IRepository<Comment>
    {
        private readonly IDbConnection _db = db;

        public IEnumerable<Comment> GetAll() =>
            _db.Query<Comment>("SELECT * FROM Comments WHERE DeletedAt IS NULL");

        public Comment? GetById(Guid id) =>
            _db.QueryFirstOrDefault<Comment>("SELECT * FROM Comments WHERE Id = @Id AND DeletedAt IS NULL", new { Id = id });

        public void Create(Comment comment) =>
            _db.Execute("INSERT INTO Comments(Id, PostId, UserId, Text, Likes, CreatedAt) VALUES(@Id, @PostId, @UserId, @Text, @Likes, @CreatedAt)", comment);

        public void Update(Comment comment) =>
            _db.Execute("UPDATE Comments SET Text = @Text, Likes = @Likes WHERE Id = @Id", comment);

        public void Delete(Guid id) =>
            _db.Execute("UPDATE Comments SET DeletedAt = @DeletedAt WHERE Id = @Id", new { DeletedAt = DateTime.Now, Id = id });

        public Comment? GetMostLikedByPost(Guid postId) =>
            _db.QueryFirstOrDefault<Comment>(
                "SELECT TOP 1 * FROM Comments WHERE PostId = @PostId AND DeletedAt IS NULL ORDER BY Likes DESC",
                new { PostId = postId });

        public int GetCommentCountByPost(Guid postId) =>
            _db.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM Comments WHERE PostId = @PostId AND DeletedAt IS NULL",
                new { PostId = postId });

        public (Guid UserId, int TotalLikes) GetUserWithMostLikes() =>
            _db.QueryFirstOrDefault<(Guid, int)>(@"
                SELECT TOP 1 UserId, SUM(Likes) as TotalLikes
                FROM (
                    SELECT UserId, Likes FROM Comments WHERE DeletedAt IS NULL
                    UNION ALL
                    SELECT UserId, Likes FROM Posts WHERE DeletedAt IS NULL
                ) combined
                GROUP BY UserId
                ORDER BY TotalLikes DESC");
    }
}