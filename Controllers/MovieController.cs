using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;

public class MovieController : Controller
{
    //Data (static lists)
    private static readonly List<Movie> Movies = new()
    {
        new Movie { Id = 1, Name = "Inception" },
        new Movie { Id = 2, Name = "The Matrix" },
        new Movie { Id = 3, Name = "Interstellar" },
        new Movie { Id = 4, Name = "Blade Runner 2049" }
    };

    private static readonly List<Customer> Customers = new()
    {
        new Customer { Id = 1, Name = "Alice" },
        new Customer { Id = 2, Name = "Bob" },
        new Customer { Id = 3, Name = "Sara" }
    };

    //ex7
    [Route("Movie")]
    [Route("Movie/Index")]
    public IActionResult Index() => View(Movies);

    [Route("Movie/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var movie = Movies.FirstOrDefault(m => m.Id == id);
        return movie is null ? NotFound() : View(movie);
    }

    //ex1->4
    [Route("Movie/Edit/{id:int}")]
    public IActionResult Edit(int id) => Content("Test Id " + id);

    [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month)
        => Content(month.HasValue
            ? $"Released: {year}/{month:00}"
            : $"Released: {year} (all months)");

    //ex5
    [Route("Movie/WithCustomers")]
    public IActionResult WithCustomers()
    {
        var vm = new MovieCustomerViewModel
        {
            Movie = new Movie { Id = 1, Name = "Inception" },
            Customers = Customers
        };
        return View(vm);
    }

    //ex6
    [Route("Movie/CustomerDetails/{id:int}")]
    public IActionResult CustomerDetails(int id)
    {
        var customer = Customers.FirstOrDefault(c => c.Id == id);
        return customer is null ? Content("Client introuvable") : Content(customer.Name);
    }
}