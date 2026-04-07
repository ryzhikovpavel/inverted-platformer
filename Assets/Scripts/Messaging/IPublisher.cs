namespace Framework.Messaging
{
    public interface IPublisher<TMessage>
    {
        void Publish(TMessage message);
    }
}
