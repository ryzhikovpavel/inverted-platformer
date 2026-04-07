namespace Game.Input
{
    public interface IInputProvider
    {
        float MoveDirection { get; }
        bool JumpPressed { get; }
    }
}
