namespace Game.UI
{
    public enum ControlType
    {
        Buttons = 0,
        Joystick = 1
    }

    public enum ControlHand
    {
        Right = 0,
        Left = 1
    }

    public static class ControlSettingsKeys
    {
        public const string ControlType = "control_type";
        public const string ControlHand = "control_hand";
    }
}
