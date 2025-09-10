namespace CustomAuthFilterDemo.Models
{
    public class UserStore
    {
        public static List<User> Users =
        [
            new User {Id = 1, Name = "Alice", Email ="Alice@Example.com",  Password = "1", Permissions = ["Create", "View", "List"],
                SubscriptionLevel = "Pro", Department = "HR", SubscriptionExpiresOn = DateTime.UtcNow.AddDays(5) },
            new User {Id = 2, Name = "Bob", Email ="Bob@Example.com",  Password = "1", Permissions = [ "Update", "View"],
                SubscriptionLevel = "Free", Department = "IT" },
            new User {Id = 3, Name = "Foo", Email ="Foo@Example.com", Password = "1", Permissions = [ "Delete", "View", "List"],
                SubscriptionLevel = "Premium", Department = "HR", SubscriptionExpiresOn = DateTime.UtcNow.AddDays(-2) },
            new User {Id = 4, Name = "Eve", Email ="Eve@Example.com", Password = "1", Permissions = [ "Create", "Update", "View", "List"],
                SubscriptionLevel = "Premium", Department = "Sales", SubscriptionExpiresOn = DateTime.UtcNow.AddDays(30) }
        ];
    }
}
