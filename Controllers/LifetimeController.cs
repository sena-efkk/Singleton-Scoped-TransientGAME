using DiceGameAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiceGameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController] // Swagger'ın bunu görmesi için bu şart!
    public class LifetimeController : ControllerBase
    {
        private readonly ITransientService _transient1;
        private readonly ITransientService _transient2;

        private readonly IScopedService _scoped1;
        private readonly IScopedService _scoped2;

        private readonly ISingletonService _singleton1;
        private readonly ISingletonService _singleton2;

        public LifetimeController(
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

        [HttpGet] 
        public IActionResult GetLifetimes()
        {
            // HTML string birleştirmek ameleliktir. 
            // API'de anonim obje oluştururuz, Framework onu JSON'a çevirir.
            var response = new
            {
                Transient = new 
                {
                    Instance1 = _transient1.GetOpetationId(),
                    Instance2 = _transient2.GetOpetationId(),
                    Comment = "Her çağrıda değişmeli (Farklı GUID)"
                },
                Scoped = new
                {
                    Instance1 = _scoped1.GetOpetationId(),
                    Instance2 = _scoped2.GetOpetationId(),
                    Comment = "Bu istek içinde AYNI olmalı, sayfayı yenileyince değişmeli"
                },
                Singleton = new
                {
                    Instance1 = _singleton1.GetOpetationId(),
                    Instance2 = _singleton2.GetOpetationId(),
                    Comment = "Uygulama kapanana kadar asla değişmemeli"
                }
            };

            return Ok(response);
        }
    }
}