using ConsoleApp40.Entity;
using ConsoleApp40.Repository;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Linq;

namespace ConsoleApp40
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IDbConnection db = new SqlConnection(@"
                Data Source=(LocalDB)\MSSQLLocalDB;
                Initial Catalog=DapperAppDb;
                Integrated Security=True");

            db.Execute(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id UNIQUEIDENTIFIER PRIMARY KEY,
                    Name NVARCHAR(255) NOT NULL,
                    Surname NVARCHAR(255) NOT NULL,
                    Age INT NOT NULL
                );
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Posts' AND xtype='U')
                CREATE TABLE Posts (
                    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                    UserId UNIQUEIDENTIFIER NOT NULL,
                    Title NVARCHAR(200) NOT NULL,
                    Likes INT NOT NULL DEFAULT 0,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    DeletedAt DATETIME NULL,
                    CONSTRAINT fk_post_user FOREIGN KEY (UserId) REFERENCES Users(Id)
                );
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Comments' AND xtype='U')
                CREATE TABLE Comments (
                    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                    PostId UNIQUEIDENTIFIER NOT NULL,
                    UserId UNIQUEIDENTIFIER NOT NULL,
                    Text NVARCHAR(1000) NOT NULL,
                    Likes INT NOT NULL DEFAULT 0,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    DeletedAt DATETIME NULL,
                    CONSTRAINT fk_comment_post FOREIGN KEY (PostId) REFERENCES Posts(Id),
                    CONSTRAINT fk_comment_user FOREIGN KEY (UserId) REFERENCES Users(Id)
                );
            ");

            IRepository<User> userRepo = new UserRepository(db);
            IRepository<Post> postRepo = new PostRepository(db);
            CommentRepository commentRepo = new CommentRepository(db);

            var user1 = new User { Id = Guid.NewGuid(), Name = "tom", Surname = "due", Age = 25 };
            var user2 = new User { Id = Guid.NewGuid(), Name = "alex", Surname = "jackson", Age = 30 };
            var user3 = new User { Id = Guid.NewGuid(), Name = "bill", Surname = "white", Age = 22 };
            userRepo.Create(user1);
            userRepo.Create(user2);
            userRepo.Create(user3);

            Console.WriteLine("all users");
            userRepo.GetAll().ToList().ForEach(Console.WriteLine);

            var post1 = new Post { Id = Guid.NewGuid(), UserId = user1.Id, Title = "hello world", Likes = 10, CreatedAt = DateTime.Now };
            var post2 = new Post { Id = Guid.NewGuid(), UserId = user2.Id, Title = "second post", Likes = 5, CreatedAt = DateTime.Now };
            var post3 = new Post { Id = Guid.NewGuid(), UserId = user3.Id, Title = "bill's post", Likes = 20, CreatedAt = DateTime.Now };
            postRepo.Create(post1);
            postRepo.Create(post2);
            postRepo.Create(post3);

            Console.WriteLine("\nall posts");
            postRepo.GetAll().ToList().ForEach(Console.WriteLine);

            var comments = new List<Comment>
            {
                new Comment { Id = Guid.NewGuid(), PostId = post1.Id, UserId = user2.Id, Text = "nice post",     Likes = 15, CreatedAt = DateTime.Now },
                new Comment { Id = Guid.NewGuid(), PostId = post1.Id, UserId = user3.Id, Text = "great",         Likes = 3,  CreatedAt = DateTime.Now },
                new Comment { Id = Guid.NewGuid(), PostId = post2.Id, UserId = user1.Id, Text = "interesting",   Likes = 8,  CreatedAt = DateTime.Now },
                new Comment { Id = Guid.NewGuid(), PostId = post2.Id, UserId = user3.Id, Text = "not bad",       Likes = 2,  CreatedAt = DateTime.Now },
                new Comment { Id = Guid.NewGuid(), PostId = post3.Id, UserId = user1.Id, Text = "love this",     Likes = 25, CreatedAt = DateTime.Now },
                new Comment { Id = Guid.NewGuid(), PostId = post3.Id, UserId = user2.Id, Text = "well written",  Likes = 12, CreatedAt = DateTime.Now },
            };
            comments.ForEach(commentRepo.Create);

            Console.WriteLine("\nall comments");
            commentRepo.GetAll().ToList().ForEach(Console.WriteLine);

            Console.WriteLine("\nmost liked comment by post");
            foreach (var post in new[] { post1, post2, post3 })
            {
                var top = commentRepo.GetMostLikedByPost(post.Id);
                Console.WriteLine($"post [{post.Title}] -> {(top != null ? top.ToString() : "no comments")}");
            }

            Console.WriteLine("\ncomment count by post");
            foreach (var post in new[] { post1, post2, post3 })
            {
                var count = commentRepo.GetCommentCountByPost(post.Id);
                Console.WriteLine($"post [{post.Title}] -> {count} comments");
            }

            Console.WriteLine("\nuser with most total likes");
            var result = commentRepo.GetUserWithMostLikes();
            var topUser = userRepo.GetById(result.UserId);
            Console.WriteLine($"{topUser} | total likes: {result.TotalLikes}");

            Console.ReadKey();
        }
    }
}