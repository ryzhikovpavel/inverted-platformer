namespace Framework.Messaging
{
    public interface IGlobalMessageFilters<TMessage>
    {
        IGlobalMessageFilters<TMessage> Add(MessageHandlerFilter<TMessage> filter);
    }
}
