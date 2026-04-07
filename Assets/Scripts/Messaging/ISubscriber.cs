using System;

namespace Framework.Messaging
{
    public interface ISubscriber<TMessage>
    {
        IDisposable Subscribe(IMessageHandler<TMessage> handler,
                              params MessageHandlerFilter<TMessage>[] filters);
    }
}
