namespace IndkoebsGenieBackend.Database.Entitites
{
    public class ShoppingList
    {
        public int Id { get; set; }

        // Relationships
        public ICollection<User> users { get; set; } = new List<User>();

        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public DateOnly CreatedAt { get; set; }
    }
}
