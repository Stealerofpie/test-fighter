using Godot;

public partial class EventBus : Node
{
    public static EventBus Instance { get; private set; }

    [Signal] public delegate void AbilityChangedEventHandler();

    public override void _Ready()
    {
        Instance = this;
    }

    public void EmitAbilityChanged()
    {
        EmitSignal(SignalName.AbilityChanged);
    }
}