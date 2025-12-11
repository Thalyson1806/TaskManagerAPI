namespace TaskManagerAPI.Models
{
    public class Role
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Navigation property - todos os usuários com este papel
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}