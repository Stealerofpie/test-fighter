using Godot;

[GlobalClass]
public partial class CharacterData : Resource
{
    [Export] public string Name { get; set; }

    [ExportGroup("Stats")]
	[Export] public int MaxHits { get; set; } = 3;
	[Export] public int HitValue { get; set; } = 1; // How many hits are added on hit
    [Export] public float Speed = 100f;
	[Export] public float Deceleration = 500f;
	[Export] public float Acceleration = 2000f;
	[Export] public float JumpVelocity = -200f;
	[Export] public float DoublejumpVelocity = -200f;
    [Export] public float GroundFriction = 1000f; // Units per second lost

    [ExportGroup("Visuals")]
    [Export] public PackedScene SpriteNodeScene { get; set; }
    [Export] public string PortraitLink;

}