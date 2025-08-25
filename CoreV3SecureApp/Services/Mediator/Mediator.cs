using System.Collections.Generic;

namespace CoreV3SecureApp.Services.Mediator
{
    public class Mediator : IMediator
    {
        private readonly List<object> _handlers = new();

        public void Register(object handler) => _handlers.Add(handler);

        public void Notify(string sender, string ev)
        {
            foreach (var handler in _handlers)
            {
                // In real use, reflect to call handlers
                System.Console.WriteLine($"Mediator: {sender} triggered {ev}");
            }
        }
    }
}
