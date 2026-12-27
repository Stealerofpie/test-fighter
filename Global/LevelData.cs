using System.Collections.Generic;
using Godot;

public enum LevelType { Forest, Canal, Sewer, }

public static class LevelData
{
    public static class Forest
    {
        public readonly static Dictionary<int, string> LevelList = new()
        {
            {1, "res://Scenes/World/Forest/ForestStage1.tscn"},
            {2, "res://Scenes/World/Forest/ForestStage2.tscn"},
            {3, "res://Scenes/World/Forest/ForestStage3.tscn"},
        };
    }

    public static class Canal
    {
        
    }

    public static class Sewer
    {
        
    }

    public static string GetRandomLevel(LevelType levelType)
    {
        switch (levelType)
        {
            case LevelType.Forest:
                int rand = GD.RandRange(1, Forest.LevelList.Count);
                return Forest.LevelList[rand];
                
            case LevelType.Canal:
                return Forest.LevelList[1];
            
            case LevelType.Sewer:
                return Forest.LevelList[1];
        }
        
        return Forest.LevelList[1];
    }

}