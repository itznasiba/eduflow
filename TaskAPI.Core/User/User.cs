namespace TaskAPI.Core.User
{
    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public bool IsAdmin { get; set; }

        // Initialize collections to avoid nullability/mapping issues
        public ICollection<Product.Product>? Products { get; set; } = new List<Product.Product>();
        public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
