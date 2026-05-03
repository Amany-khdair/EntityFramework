namespace EF_Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                ApplicationDbContext app = new ApplicationDbContext();

                // CREATE             
                List<User> users = new List<User>() { 
                    new User() { Id = 1, Name = "Amany", Price = 300 },
                    new User() { Id = 2, Name = "Sara", Price = 400 }
                };            
                app.Users.AddRange(users);
                app.SaveChanges();

                // READ
                var usersr = app.Users.ToList();
                foreach (var user in usersr)
                {
                    Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Price: {user.Price}");
                }

                // UPDATE             
                app.Users.Update(new User() { 
                    Id = 1, Name = "Amany", Price = 3500 
                });
                //var user = app.Users.FirstOrDefault(u => u.Id == 1);
                //if (user != null)
                //{
                //    user.Price = 3500;
                //}
            
                app.SaveChanges();

                // DELETE
                app.Users.Remove(new User() { 
                    Id = 2, Name = "Sara", Price = 400 
                });
                //var user = app.Users.FirstOrDefault(u => u.Id == 2);
                //if (user != null)
                //{
                //    app.Users.Remove(user);
                //}
                app.SaveChanges();

                //LINQ
                var highPriceUsers = app.Users.Where(u => u.Price > 1000).ToList();
                foreach (var user in highPriceUsers) {
                    Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Price: {user.Price}");
                }

                var sortedUsers = app.Users.OrderByDescending(u => u.Price).ToList();
                foreach (var user in sortedUsers) {
                    Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Price: {user.Price}");
                }

                var searchedUser = app.Users.Where(u => u.Name.Contains("A")).ToList();
                foreach (var user in searchedUser) {
                    Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Price: {user.Price}");
                }

        }
    }
}
