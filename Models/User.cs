namespace Peyk.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Mobile { get; set; }
        public string Password { get; set; }
        public required string Role { get; set; }
    }
}
