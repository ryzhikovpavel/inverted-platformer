namespace Framework.Messaging
{
    public abstract class MessageHandlerFilter<TMessage> : IMessageHandlerFilter
    {
        public abstract FilterResult Handle(ref TMessage message);
    }
}
