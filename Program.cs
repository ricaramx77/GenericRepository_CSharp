using GenericRepository_CSharp.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

class Program
{
    static async Task Main(string[] args)
    {

        var services = new ServiceCollection();

        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("DemoDb"));

        //Scoped es necesario cuando el repositorio depende de recursos como el DbContext de EF Core, el cual debe ser de corta duración y estar vinculado al ciclo de vida de una solicitud.        
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        
        //Singleton es seguro cuando el repositorio no tiene dependencias externas y solo mantiene un estado simple en memoria.
        //services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));  		
        // ----------------------------------------------------------------------------------

        var provider = services.BuildServiceProvider();

        var bookRepo = provider.GetRequiredService<IRepository<Book>>();
        var customerRepo = provider.GetRequiredService<IRepository<Customer>>();

        await bookRepo.AddAsync(new Book { Id = 1, Title = "Refactoring", Author = "Martin Fowler" });
        await bookRepo.AddAsync(new Book { Id = 2, Title = "DDD", Author = "Eric Evans" });

        var books = await bookRepo.GetAllAsync();
        Console.WriteLine("Books in repository:");

        foreach (var book in books)
        {
            Console.WriteLine($"{book.Id} - {book.Title} by {book.Author}");
        }

        await customerRepo.AddAsync(new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com" });
        await customerRepo.AddAsync(new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com" });

        var customers = await customerRepo.GetAllAsync();
        Console.WriteLine("Customers in repository:");

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.Id} - {customer.Name} ({customer.Email})");
        }
    }
}