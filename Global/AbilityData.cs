using System.Collections.Generic;

public static class AbilityData
{
    public static class Melee
    {
        public readonly static Dictionary<string, Attack> AttackList = new()
        {
            {"Strike", new AttackStrike()},
            {"Headbutt", new AttackHeadbutt()},
            {"Kick", new AttackKick()},
            {"Uppercut", new AttackUppercut()},
            {"Jab", new AttackJab()},
            {"Tackle", new AttackTackle()},
        };
    }

    public static class Ranged
    {
        public readonly static Dictionary<string, Attack> AttackList = new()
        {
            {"Shoot", new AttackShoot()},
            {"FlyingHeadbutt", new AttackFlyingHeadbutt()},
            {"Spear", new AttackSpear()},
            {"HitTrap", new AttackTrapHit()},
            {"Harpoon", new AttackHarpoon()},
        };
    }

    public static class Movement
    {
        public readonly static Dictionary<string, Attack> AttackList = new()
        {
            {"Dash", new AttackDash()},
            {"DoubleJump", new AttackDoublejump()},
            {"Teleport", new AttackTeleport()},
            {"Switch", new AttackSwitch()},
            {"Tether", new AttackTether()},
        };
    }

    public static class Ability
    {
        public readonly static Dictionary<string, Attack> AttackList = new()
        {
            {"BubbleShield", new AttackShield()},
            {"Dodge", new AttackDodge()},
            {"Invisibility", new AttackInvisibility()},
            {"ForcePush", new AttackForcePush()},
            {"SneezePowder", new AttackSneezePowder()},
        };
    }

    public static Attack GetAttack(string attackName)
    {
        Attack attack = new AttackNull();

        if (Melee.AttackList.TryGetValue(attackName, out Attack val))
            attack = val;

        else if (Ranged.AttackList.TryGetValue(attackName, out val))
            attack = val;

        else if (Movement.AttackList.TryGetValue(attackName, out val))
            attack = val;

        else if (Ability.AttackList.TryGetValue(attackName, out val))
            attack = val;

        return attack;
    }

    public static List<string> GetFullAttackList()
    {
        List<string> list = [];

        foreach (string name in Melee.AttackList.Keys)
        {
            list.Add(name);
        }

        foreach (string name in Ranged.AttackList.Keys)
        {
            list.Add(name);
        }

        foreach (string name in Movement.AttackList.Keys)
        {
            list.Add(name);
        }

        foreach (string name in Ability.AttackList.Keys)
        {
            list.Add(name);
        }

        return list;
    }
}

public enum AttackName
{
    Strike, Dash, DoubleJump, FlyingHeadbutt, Headbutt, Kick, Null, Shield, Shoot, Uppercut, Tackle,
    Teleport, Switch, Dodge, Invisibility, ForcePush, Spear, TrapHit, Jab, SneezePowder, Harpoon, Tether
}