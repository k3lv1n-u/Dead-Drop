using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionDatabase", menuName = "Missions/Database")]
public class MissionDatabase : ScriptableObject
{
    public List<Mission> missions;

    //public Mission GetRandomMission(int level)
    //{
    //    var availableMissions = missions.Where(m => m.minLevel <= level).ToList();
    //    return availableMissions[Random.Range(0, availableMissions.Count)];
    //}
}

[System.Serializable]
public class Mission
{
    public string missionName;
    //public int minLevel;
    public string targetScene;
    public GameObject treasurePrefab;
    public Vector3 treasurePosition;
    //public int locationCount = 1;
    //public LocationDistribution locationDistribution;
    //public int enemyCount; // For future use
    //public int npcCount;   // For future use
    public Mission(string missionName, string targetScene, TreasureType treasurePrefab, Vector3 position)
    {
        this.missionName = missionName;
        this.targetScene = targetScene;
        this.treasurePrefab = treasurePrefab switch
        {
            TreasureType.yellow => Resources.Load<GameObject>("Prefab/Treasure/yellow"),
            TreasureType.red => Resources.Load<GameObject>("Prefab/Treasure/red"),
            TreasureType.blue => Resources.Load<GameObject>("Prefab/Treasure/blue"),
            _ => null
        };
        this.treasurePosition = position;
    }
}

public enum LocationDistribution
{
    Clustered,
    Scattered,
    Linear
}
public enum TreasureType
{
    yellow,
    blue,
    red,
}