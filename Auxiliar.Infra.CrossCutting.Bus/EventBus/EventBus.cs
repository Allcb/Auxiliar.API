using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;

namespace Auxiliar.Infra.CrossCutting.Bus.EventBus
{
    public interface IEvent
    {
        DateTime OccurredAt { get; }
    }

    public interface IEventHandler<in TEvent> where TEvent : IEvent
    {
        Task HandleAsync(TEvent @event);
    }

    public interface IEventBus
    {
        Task PublishAsync<TEvent>(TEvent @event) where TEvent : IEvent;

        Task SubscribeAsync<TEvent, THandler>() where TEvent : IEvent where THandler : IEventHandler<TEvent>;
    }

    /// <summary>
    /// Barramento de eventos em memória. Os handlers inscritos precisam estar registrados no container de DI.
    /// </summary>
    public class InMemoryEventBus : IEventBus
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ConcurrentDictionary<Type, List<Type>> _handlers = new();

        public InMemoryEventBus(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task PublishAsync<TEvent>(TEvent @event) where TEvent : IEvent
        {
            if (!_handlers.TryGetValue(typeof(TEvent), out List<Type> handlerTypes))
                return;

            Type[] _snapshot;
            lock (handlerTypes)
                _snapshot = handlerTypes.ToArray();

            using IServiceScope _scope = _scopeFactory.CreateScope();

            foreach (Type handlerType in _snapshot)
            {
                if (_scope.ServiceProvider.GetService(handlerType) is IEventHandler<TEvent> handler)
                    await handler.HandleAsync(@event);
            }
        }

        public Task SubscribeAsync<TEvent, THandler>() where TEvent : IEvent where THandler : IEventHandler<TEvent>
        {
            List<Type> _handlerTypes = _handlers.GetOrAdd(typeof(TEvent), _ => new List<Type>());

            lock (_handlerTypes)
            {
                if (!_handlerTypes.Contains(typeof(THandler)))
                    _handlerTypes.Add(typeof(THandler));
            }

            return Task.CompletedTask;
        }
    }
}
