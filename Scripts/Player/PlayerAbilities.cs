using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class PlayerAbilities : Resource
{
    public Attack AssignedX { get; set; }
    public Attack AssignedA { get; set; }
    public Attack AssignedY { get; set; }
    public Attack AssignedB { get; set; }

    public readonly Dictionary<AttackName, JoyButton> ButtonMap = [];

    public List<string> AvailableAttacksMelee = [];
    public List<string> AvailableAttacksRanged = [];
    public List<string> AvailableAttacksMovement = [];
    public List<string> AvailableAttacksAbility = [];

    public PlayerAbilities()
    {
        AttackNull attackNull = new AttackNull();

        AssignedX = attackNull;
        ButtonMap[attackNull.Name] = JoyButton.X;
        
        AssignedA = attackNull;
        ButtonMap[attackNull.Name] = JoyButton.A;
        
        AssignedY = attackNull;
        ButtonMap[attackNull.Name] = JoyButton.Y;

        AssignedB = attackNull;
        ButtonMap[attackNull.Name] = JoyButton.B;
    }

    public PlayerAbilities(Attack assignedX, Attack assignedA, Attack assignedY, Attack assignedB)
    {
        AssignedX = assignedX;
        ButtonMap[assignedX.Name] = JoyButton.X;

        AssignedA = assignedA;
        ButtonMap[assignedA.Name] = JoyButton.A;
        
        AssignedY = assignedY;
        ButtonMap[assignedY.Name] = JoyButton.Y;

        AssignedB = assignedB;
        ButtonMap[assignedB.Name] = JoyButton.B;
    }

    public void Assign(JoyButton joyButton, Attack attack)
    {
        switch (joyButton)
        {
            case JoyButton.X:
                AssignedX = attack;
                ButtonMap[attack.Name] = JoyButton.X;
                break;

            case JoyButton.A:
                AssignedA = attack;
                ButtonMap[attack.Name] = JoyButton.A;
                break;
            
            case JoyButton.Y:
                AssignedY = attack;
                ButtonMap[attack.Name] = JoyButton.Y;
                break;

            case JoyButton.B:
                AssignedB = attack;
                ButtonMap[attack.Name] = JoyButton.B;
                break;            
        }
    }

    public bool CheckAssigned(Attack attack)
    {
        return AssignedX?.GetType() == attack.GetType() ||
               AssignedA?.GetType() == attack.GetType() ||
               AssignedY?.GetType() == attack.GetType() ||
               AssignedB?.GetType() == attack.GetType();
    }

    public bool TryGetAssignedAttackButton(Attack attack, out JoyButton btn)
    {
        btn = JoyButton.Invalid;

        if (CheckAssigned(attack))
        {
            if (AssignedX?.GetType() == attack.GetType()) btn = JoyButton.X;
            else if (AssignedY?.GetType() == attack.GetType()) btn = JoyButton.Y;
            else if (AssignedB?.GetType() == attack.GetType()) btn = JoyButton.B;

            return true;
        }
        else
        {
            return false;
        }
    }
    
    public bool CheckAndUnassign(Attack attack, out JoyButton joyButton)
    {
        joyButton = JoyButton.Invalid;
        AttackNull attackNull = new AttackNull();

        if (!CheckAssigned(attack)) return false;

        if (AssignedX?.GetType() == attack.GetType())
        {
            joyButton = JoyButton.X;
            AssignedX = new AttackNull();
            ButtonMap[attackNull.Name] = JoyButton.X;
        }
        
        else if (AssignedA?.GetType() == attack.GetType())
        {
            joyButton = JoyButton.A;
            AssignedA = new AttackNull();
            ButtonMap[attackNull.Name] = JoyButton.A;
        }
        
        else if (AssignedY?.GetType() == attack.GetType())
        {
            joyButton = JoyButton.Y;
            AssignedY = new AttackNull();
            ButtonMap[attackNull.Name] = JoyButton.Y;
        }
        
        else if (AssignedB?.GetType() == attack.GetType())
        {
            joyButton = JoyButton.B;
            AssignedB = new AttackNull();
            ButtonMap[attackNull.Name] = JoyButton.B;
        }

        return true;
    }

    public void AddToChosenCategory(string attackName)
    {
        if (AbilityData.Melee.AttackList.ContainsKey(attackName))
        {
            AvailableAttacksMelee.Add(attackName);
        }
        else if (AbilityData.Ranged.AttackList.ContainsKey(attackName))
        {
            AvailableAttacksRanged.Add(attackName);
        }
        else if (AbilityData.Movement.AttackList.ContainsKey(attackName))
        {
            AvailableAttacksMovement.Add(attackName);
        }
        else if (AbilityData.Ability.AttackList.ContainsKey(attackName))
        {
            AvailableAttacksAbility.Add(attackName);
        }
    }
}