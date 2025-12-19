
namespace DiceGameAPI.Services
{
    public class OperationService : IScopedService, ITransientService, ISingletonService
    {
        private readonly Guid _id;
        public OperationService()
        {
            _id = Guid.NewGuid();
        }
        public Guid GetOpetationId()
        {
            return _id;
        }
    }
}