namespace IndkoebsGenieBackend.Database.Entitites
{
    public class User
    {
        public int Id { get; set; }
        public string Firstname { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
    }
}
