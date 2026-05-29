using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewLevelData", menuName = "Level Data")]
public class LevelData : ScriptableObject
{
    public int levelID;

    [Header("Map Size")]
    public int rows = 10;
    public int cols = 10;

    [Header("Positions")]
    public Vector2 playerStartPosition;
    public Vector2 goalPosition;

    [Header("Enemies & Obstacles")]
    public List<Vector2Int> enemyPositions;
    public Vector2[] obstaclePositions;
    public Vector2[] laserPositions;
    public List<Vector2Int> keyPositions;

    [Header("Difficulty Settings")]
    public float policeMoveSpeed = 0.5f;

    [Header("Energy Settings")]
    public int maxEnergy;
}