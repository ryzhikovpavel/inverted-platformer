using System;
using System.Collections.Generic;

namespace Framework.Messaging
{
    public interface IMessagesContext
    {
        Messages Messages { get; }
    }
    
    public class Messages : IDisposable
    {
        private readonly Messages _parent;
        private readonly Dictionary<Type, IMessageBroker> _brokers = new();

        public Messages(Messages parent = null) => _parent = parent;

        public IGlobalMessageFilters<T> Register<T>()
        {
            var type = typeof(T);

            if (_brokers.ContainsKey(type))
                throw new InvalidOperationException(
                    $"Message type {type.Name} is already registered at this level.");

            var parent = _parent;
            while (parent != null)
            {
                if (parent._brokers.ContainsKey(type))
                    throw new InvalidOperationException(
                        $"Message type {type.Name} is already registered in a parent context.");
                parent = parent._parent;
            }

            var broker = new MessageBroker<T>();
            _brokers[type] = broker;
            return broker;
        }

        public IPublisher<T> GetPublisher<T>() => Resolve<T>();

        public ISubscriber<T> GetSubscriber<T>() => Resolve<T>();

        public bool TryGetPublisher<T>(out IPublisher<T> publisher)
        {
            var broker = TryResolve<T>();
            publisher = broker;
            return broker != null;
        }

        public bool TryGetSubscriber<T>(out ISubscriber<T> subscriber)
        {
            var broker = TryResolve<T>();
            subscriber = broker;
            return broker != null;
        }

        public void Dispose()
        {
            foreach (var broker in _brokers.Values)
                broker.Dispose();
            _brokers.Clear();
        }

        private MessageBroker<T> Resolve<T>()
        {
            var broker = TryResolve<T>();
            if (broker != null) return broker;

            throw new InvalidOperationException(
                $"Message type {typeof(T).Name} is not registered in the message tree.");
        }

        private MessageBroker<T> TryResolve<T>()
        {
            if (_brokers.TryGetValue(typeof(T), out var broker))
                return (MessageBroker<T>)broker;

            if (_parent != null)
                return _parent.TryResolve<T>();

            return null;
        }
    }
}
