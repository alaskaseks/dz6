namespace ConsoleApp40.Entity
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public int Age { get; set; }

        public override string ToString() =>
            $"[{Id}] {Name} {Surname} | age: {Age}";
    }
}