using ConsoleApp40.Entity;
using ConsoleApp40.Repository;
using Dapper;
using System.Data;

namespace ConsoleApp40.Repository
{
    public class PostRepository(IDbConnection db) : IRepository<Post>
    {
        private readonly IDbConnection _db = db;

        public IEnumerable<Post> GetAll() =>
            _db.Query<Post>("SELECT * FROM Posts WHERE DeletedAt IS NULL");

        public Post? GetById(Guid id) =>
            _db.QueryFirstOrDefault<Post>("SELECT * FROM Posts WHERE Id = @Id AND DeletedAt IS NULL", new { Id = id });

        public void Create(Post post) =>
            _db.Execute("INSERT INTO Posts(Id, UserId, Title, CreatedAt) VALUES(@Id, @UserId, @Title, @CreatedAt)", post);

        public void Update(Post post) =>
            _db.Execute("UPDATE Posts SET Title = @Title WHERE Id = @Id", post);

        public void Delete(Guid id) =>
            _db.Execute("UPDATE Posts SET DeletedAt = @DeletedAt WHERE Id = @Id", new { DeletedAt = DateTime.Now, Id = id });
    }
}