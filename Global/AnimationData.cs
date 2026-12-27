using System.Collections.Generic;
using Godot;

/// <summary>
/// Contains an enum with every animation name and respective dictionaries containing Godot's animation name.
/// </summary>
public static class AnimationData
{
    public enum AnimationName {
        Idle, Run, Jump, Fall, Crouch, Climb, AttackNull,
        Headbutt, FlyingHeadbutt, FlyingHeadbuttCharging, Kick, Shoot, Strike, Uppercut, Jab,
        TeleportDown, TeleportUp,
        DodgeStart, DodgeMiddle, DodgeEnd,
        ForcePush,
        ThrowSpear, HoldSpear,
        BlowPowder, Sneeze,
        HarpoonThrow, HarpoonPull, Harpooned,
        TetherThrow,
    }
    
    public static class Movement
    {
        public readonly static Dictionary<AnimationName, string> AnimationDictionary = new()
        {
            {AnimationName.Idle, "movement/idle"},
            {AnimationName.Run, "movement/run"},
            {AnimationName.Jump, "movement/jump"},
            {AnimationName.Fall, "movement/fall"},
            {AnimationName.Crouch, "movement/crouch"},
            {AnimationName.Climb, "movement/climb"},
        };
    }

    public static class Attacks
    {
        public readonly static Dictionary<AnimationName, string> AnimationDictionary = new()
        {
            {AnimationName.AttackNull, null},
            {AnimationName.Headbutt, "attack/headbutt"},
            {AnimationName.FlyingHeadbutt, "attack/flyingHeadbutt"},
            {AnimationName.FlyingHeadbuttCharging, "attack/flyingHeadbuttCharging"},
            {AnimationName.Kick, "attack/kick"},
            {AnimationName.Shoot, "attack/shoot"},
            {AnimationName.Strike, "attack/strike"},
            {AnimationName.Uppercut, "attack/uppercut"},
            {AnimationName.TeleportDown, "attack/teleportDown"},
            {AnimationName.TeleportUp, "attack/teleportUp"},
            {AnimationName.DodgeStart, "attack/dodgeStart"},
            {AnimationName.DodgeMiddle, "attack/dodgeMiddle"},
            {AnimationName.DodgeEnd, "attack/dodgeEnd"},
            {AnimationName.ForcePush, "attack/forcePush"},
            {AnimationName.ThrowSpear, "attack/throwSpear"},
            {AnimationName.HoldSpear, "attack/holdSpear"},
            {AnimationName.Jab, "attack/jab"},
            {AnimationName.BlowPowder, "attack/blowPowder"},
            {AnimationName.HarpoonThrow, "attack/harpoonThrow"},
            {AnimationName.HarpoonPull, "attack/harpoonPull"},
            {AnimationName.TetherThrow, "attack/lassoThrow"},
        };
    }

    public static class Effects
    {
        public readonly static Dictionary<AnimationName, string> AnimationDictionary = new()
        {
            {AnimationName.Sneeze, "effects/sneeze"},
            {AnimationName.Harpooned, "effects/harpooned"},
        };
    }

    /// <summary>
    /// Checks for the animation with the appropriate name and provides that value.
    /// </summary>
    /// <param name="name">Enum name for the animation.</param>
    /// <param name="result">The string for the animation used in Godot.</param>
    /// <returns></returns>
    public static bool TryGetAnimation(AnimationName name, out string result)
    {
        result = "";

        foreach (var key in Movement.AnimationDictionary.Keys)
        {
            if (name == key)
            {
                result = Movement.AnimationDictionary[name];
                return true;
            }
        }

        foreach (var key in Attacks.AnimationDictionary.Keys)
        {
            if (name == key)
            {
                result = Attacks.AnimationDictionary[name];
                return true;
            }
        }

        foreach (var key in Effects.AnimationDictionary.Keys)
        {
            if (name == key)
            {
                result = Effects.AnimationDictionary[name];
                return true;
            }
        }

        GD.Print("Animation not found");
        return false;
    }

    public static string GetAnimation(AnimationName name)
    {
        if (TryGetAnimation(name, out string result))
        {
            return result;
        }
        else
        {
            return "";
        }

    }
}