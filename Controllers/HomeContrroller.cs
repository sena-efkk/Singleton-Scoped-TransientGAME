using DiceGameAPI.Services;
using Microsoft.AspNetCore.Mvc;
namespace DiceGameAPI.Controllers
{
    
public class HomeController : Controller
{
    private readonly ITransientService _transient1;
    private readonly ITransientService _transient2;
    
    private readonly IScopedService _scoped1;
    private readonly IScopedService _scoped2;
    
    private readonly ISingletonService _singleton1;
    private readonly ISingletonService _singleton2;

    public HomeController(
        ITransientService transient1, ITransientService transient2,
        IScopedService scoped1, IScopedService scoped2,
        ISingletonService singleton1, ISingletonService singleton2)
    {
        _transient1 = transient1;
        _transient2 = transient2;
        _scoped1 = scoped1;
        _scoped2 = scoped2;
        _singleton1 = singleton1;
        _singleton2 = singleton2;
    }

    public IActionResult Index()
    {
        // Ekrana basıp GUID'leri karşılaştıracağız
        var message = $"<strong>Transient 1:</strong> {_transient1.GetOpetationId()} <br/>" +
                      $"<strong>Transient 2:</strong> {_transient2.GetOpetationId()} <br/>" +
                      $"<hr/>" +
                      $"<strong>Scoped 1:</strong> {_scoped1.GetOpetationId()} <br/>" +
                      $"<strong>Scoped 2:</strong> {_scoped2.GetOpetationId()} <br/>" +
                      $"<hr/>" +
                      $"<strong>Singleton 1:</strong> {_singleton1.GetOpetationId()} <br/>" +
                      $"<strong>Singleton 2:</strong> {_singleton2.GetOpetationId()}";

        return Content(message, "text/html");
    }
}
}