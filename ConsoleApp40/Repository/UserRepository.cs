using ConsoleApp40.Entity;
using ConsoleApp40.Repository;
using Dapper;
using System.Data;

namespace ConsoleApp40.Repository
{
    public class UserRepository(IDbConnection db) : IRepository<User>
    {
        private readonly IDbConnection _db = db;

        public IEnumerable<User> GetAll() =>
            _db.Query<User>("SELECT * FROM Users");

        public User? GetById(Guid id) =>
            _db.QueryFirstOrDefault<User>("SELECT * FROM Users WHERE Id = @Id", new { Id = id });

        public void Create(User user) =>
            _db.Execute("INSERT INTO Users(Id, Name, Surname, Age) VALUES(@Id, @Name, @Surname, @Age)", user);

        public void Update(User user) =>
            _db.Execute("UPDATE Users SET Name = @Name, Surname = @Surname, Age = @Age WHERE Id = @Id", user);

        public void Delete(Guid id) =>
            _db.Execute("DELETE FROM Users WHERE Id = @Id", new { Id = id });
    }
}