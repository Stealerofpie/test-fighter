using Godot;

public partial class PlayerCombat : Node2D
{
    [Export] private Area2D _hurtbox;
    [Export] private Area2D _hitbox;

    public void SetupPlayerPort(int playerIndex) // 0 for P1, 1 for P2
    {
        // Clear default layers and masks
        _hurtbox.CollisionLayer = 0;
        _hurtbox.CollisionMask = 0;
        _hitbox.CollisionLayer = 0;
        _hitbox.CollisionMask = 0;

        if (playerIndex == 0)
        {
            // P1: Am Hurtbox 1, Hitbox 1 checks for Hurtbox 2
            _hurtbox.CollisionLayer = 1u << (3 - 1); // Layer 3 (P1_Hurtbox)
            _hitbox.CollisionLayer  = 1u << (4 - 1); // Layer 4 (P1_Hitbox)
            _hitbox.CollisionMask   = 1u << (5 - 1); // Mask 5  (P2_Hurtbox)
        }
        else if (playerIndex == 1)
        {
            // P2: Am Hurtbox 2, Hitbox 2 checks for Hurtbox 1
            _hurtbox.CollisionLayer = 1u << (5 - 1); // Layer 5 (P2_Hurtbox)
            _hitbox.CollisionLayer  = 1u << (6 - 1); // Layer 6 (P2_Hitbox)
            _hitbox.CollisionMask   = 1u << (3 - 1); // Mask 3  (P1_Hurtbox)
        }
    }
}