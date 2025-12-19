using DiceGameAPI.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DiceGameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly IDiceService _diceService;

        public GameController(IDiceService diceService)
        {
            _diceService = diceService;
        }

        [HttpGet("Play")]
        public IActionResult Play()
        {
            int zar = _diceService.RollDice();
            return Ok("VS Code Zar Sonucu: " + zar);
        }
    }
}