namespace Game.UI
{
    public interface ITouchControlsUI
    {
        ControlType ControlType { get; }
        bool IsActive { get; set; }
        void ApplyLayout(ControlHand hand);
        Game.Input.IInputProvider InputProvider { get; }
    }
}
