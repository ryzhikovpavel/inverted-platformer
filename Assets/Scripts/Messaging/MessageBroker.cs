using System;
using System.Collections.Generic;
using Framework.Collections;
using UnityEngine;

namespace Framework.Messaging
{
    internal interface IMessageBroker : IDisposable { }

    internal class MessageBroker<TMessage> : IMessageBroker,
                                              IPublisher<TMessage>,
                                              ISubscriber<TMessage>,
                                              IGlobalMessageFilters<TMessage>
    {
        private readonly Bag<IMessageHandler<TMessage>> _handlers = new();
        private readonly List<MessageHandlerFilter<TMessage>> _filters = new();
        private bool _isDisposed;

        public IGlobalMessageFilters<TMessage> Add(MessageHandlerFilter<TMessage> filter)
        {
            _filters.Add(filter);
            return this;
        }

        public void Publish(TMessage message)
        {
            for (int i = 0; i < _filters.Count; i++)
            {
                if (_filters[i].Handle(ref message) == FilterResult.Break)
                    return;
            }

            foreach (var handler in _handlers)
            {
                try
                {
                    handler.Handle(message);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }

        public IDisposable Subscribe(IMessageHandler<TMessage> handler,
                                      params MessageHandlerFilter<TMessage>[] filters)
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(MessageBroker<TMessage>));

            if (filters != null && filters.Length > 0)
                handler = new FilteredHandler(handler, filters);

            _handlers.Add(handler);
            return new BagItemRemover(_handlers, handler);
        }

        public void Dispose()
        {
            _isDisposed = true;
            _handlers.Clear();
            _filters.Clear();
        }

        private sealed class FilteredHandler : IMessageHandler<TMessage>
        {
            private readonly IMessageHandler<TMessage> _inner;
            private readonly MessageHandlerFilter<TMessage>[] _filters;

            public FilteredHandler(IMessageHandler<TMessage> inner,
                                   MessageHandlerFilter<TMessage>[] filters)
            {
                _inner = inner;
                _filters = filters;
            }

            public void Handle(TMessage message)
            {
                for (int i = 0; i < _filters.Length; i++)
                {
                    if (_filters[i].Handle(ref message) == FilterResult.Break)
                        return;
                }

                _inner.Handle(message);
            }
        }
    }
}
