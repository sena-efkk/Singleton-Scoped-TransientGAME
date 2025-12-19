using DiceGameAPI.Interface;

namespace DiceGameAPI.Services
{
    public class DiceService : IDiceService
    {
        public int RollDice()
        {
            var random = new Random();
            return random.Next(1, 7);
        }
    }
}