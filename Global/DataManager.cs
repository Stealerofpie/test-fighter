using System;
using System.Collections.Generic;
using Godot;

public partial class DataManager : Node
{
    public static DataManager Instance { get; private set; }

    public CharacterData CharacterDataP1 { get; set; }
    public CharacterData CharacterDataP2 { get; set; }

    public PlayerAbilities CurrentAbilitiesP1 { get; set; }
    public PlayerAbilities CurrentAbilitiesP2 { get; set; }

    public GameSettings GameSettings { get; private set; }

    public int TotalWinsRequired { get; set; } = 3;
    public int P1WinCount { get; set; } = 0;
    public int P2WinCount { get; set; } = 0;

    public bool CheckForWin => P1WinCount >= TotalWinsRequired || P2WinCount >= TotalWinsRequired;
    public int BestOf => TotalWinsRequired + (TotalWinsRequired-1);

    public LevelType CurrentLevelType { get; set; } = LevelType.Forest;
    public string CurrentLevel { get; set; }
    public int CurrentRound { get; set; } = 0;

    public int StartingAttackQuantity { get; set; } = 3;
    public int NewAttacksPerRound { get; set; } = 3;
    private int NewAttacksRemainingP1 { get; set; }
    private int NewAttacksRemainingP2 { get; set; }
    public int GetNewAttacksRemaining(int playerID)
    {
        if (playerID == 0)
            return NewAttacksRemainingP1;
        else if (playerID == 1)
            return NewAttacksRemainingP2;
        else
            return 0;
    }

    public void NewAttackAdded(int playerID, string attackName)
    {
        if (playerID == 0)
        {
            NewAttacksRemainingP1--;
            AttackListFullP1.Remove(attackName);
        }
        
        else if (playerID == 1)
        {
            NewAttacksRemainingP2--;
            AttackListFullP2.Remove(attackName);
        }
    }

    private List<string> AttackListFullP1 = [];
    private List<string> AttackListFullP2 = [];

    private List<string> AttackListChosenP1 = [];
    private List<string> AttackListChosenP2 = [];

    public List<string> GetRemainingAttackList(int playerID)
    {
        if (playerID == 0)
            return AttackListFullP1;
        
        else if (playerID == 1)
            return AttackListFullP2;
        
        else
        {
            GD.Print("No list");
            return null;
        }
    }

    public List<string> GetChosenAttacks(int playerID, string attackType)
    {
        PlayerAbilities playerAbilities = playerID == 0 ? CurrentAbilitiesP1 : CurrentAbilitiesP2;

        return attackType switch
        {
            "melee" => playerAbilities.AvailableAttacksMelee,
            "ranged" => playerAbilities.AvailableAttacksRanged,
            "movement" => playerAbilities.AvailableAttacksMovement,
            "ability" => playerAbilities.AvailableAttacksAbility,
            _ => null,
        };
    }
    public void AddToAttackChosenList(int playerID, string attackName)
    {
        if (playerID == 0)
        {
            AttackListChosenP1.Add(attackName);
            CurrentAbilitiesP1.AddToChosenCategory(attackName);
        }
        else if (playerID == 1)
        {
            AttackListChosenP2.Add(attackName);
            CurrentAbilitiesP2.AddToChosenCategory(attackName);
        }
        else
            GD.Print("Failed to add to chosen attack list");
    }

    public override void _Ready()
    {
        Instance = this;
        CurrentAbilitiesP1 = new();
        CurrentAbilitiesP2 = new();

        GameSettings = new();

        AttackListFullP1 = AbilityData.GetFullAttackList();
        AttackListFullP2 = AbilityData.GetFullAttackList();

        NewAttacksRemainingP1 = StartingAttackQuantity;
        NewAttacksRemainingP2 = StartingAttackQuantity;
    }

    /// <summary>
    /// Resets current game data. Call when a full game has ended.
    /// </summary>
    public void ResetGame()
    {
        CurrentAbilitiesP1 = new();
        CurrentAbilitiesP2 = new();
        TotalWinsRequired = 3;
        P1WinCount = 0;
        P2WinCount = 0;
        CurrentRound = 0;
        SetLevel(LevelType.Forest);

        AttackListFullP1 = [];
        AttackListFullP2 = [];
        AttackListChosenP1 = [];
        AttackListChosenP2 = [];

        AttackListFullP1 = AbilityData.GetFullAttackList();
        AttackListFullP2 = AbilityData.GetFullAttackList();

        NewAttacksRemainingP1 = StartingAttackQuantity;
        NewAttacksRemainingP2 = StartingAttackQuantity;
    }

    // Sets current level to a random level of a particular type.
    public void SetLevel(LevelType levelType)
    {
        CurrentLevelType = levelType;
        CurrentLevel = LevelData.GetRandomLevel(levelType);
    }

    // Randomises level based on current level type selected.
    public void RandomiseLevel()
    {
        CurrentLevel = LevelData.GetRandomLevel(CurrentLevelType);
    }
}