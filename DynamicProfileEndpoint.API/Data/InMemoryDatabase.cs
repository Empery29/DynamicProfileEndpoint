namespace DynamicProfileEndpoint.API.Data
{
    public class InMemoryDatabase
    {
        public static List<User> Profiles { get; set; } = new()
        {
             new User()
             {
                    Email = "Yusluvful@yahoo.com",
                    Name = "Ajibade Temitope",
                    Stack = "Backend Developer"
             }
        };
    }
}
