using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OOPMapGenerator : MonoBehaviour
{
    public LevelData[] allLevels;
    public GameObject player;
    public GameObject Exit;
    public GameObject keyPrefab;
    public GameObject[] floorsPrefab;
    public GameObject[] wallsPrefab;
    public GameObject[] obstaclePrefabs;
    public GameObject[] enemyPrefab;
    public GameObject[] laserPrefab;

    public Identity[,] mapdata;
    public List<OOPEnemy> EnemysOnMap = new List<OOPEnemy>();
    public OOPPlayer playerScript;

    private GameObject currentMapContainer;
    [HideInInspector] public int lastLevelIndex = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) GenerateNewLevel(0);
        if (Input.GetKeyDown(KeyCode.O)) GenerateNewLevel(1);
        if (Input.GetKeyDown(KeyCode.P)) GenerateNewLevel(2);
    }

    void Start()
    {
        if (PlayerPrefs.HasKey("NextLevelID"))
        {
            int levelID = PlayerPrefs.GetInt("NextLevelID");
            GenerateNewLevel(levelID - 1);
            PlayerPrefs.DeleteKey("NextLevelID");
        }
    }

    public void GenerateNewLevel(int levelIndex)
    {
        lastLevelIndex = levelIndex;
        ClearMap();

        if (levelIndex < 0 || levelIndex >= allLevels.Length || allLevels[levelIndex] == null)
            return;

        LevelData currentLevelData = allLevels[levelIndex];

        currentMapContainer = new GameObject("MapContainer");
        mapdata = new Identity[currentLevelData.rows, currentLevelData.cols];

        // ================= MAP =================
        for (int x = -1; x < currentLevelData.rows + 1; x++)
        {
            for (int y = -1; y < currentLevelData.cols + 1; y++)
            {
                if (x == -1 || x == currentLevelData.rows || y == -1 || y == currentLevelData.cols)
                    PlaceObject(x, y, wallsPrefab[0], currentMapContainer.transform);
                else
                    PlaceObject(x, y, floorsPrefab[0], currentMapContainer.transform);
            }
        }

        // ================= PLAYER =================
        GameObject plyerObj = PlaceObject(
            (int)currentLevelData.playerStartPosition.x,
            (int)currentLevelData.playerStartPosition.y,
            player,
            currentMapContainer.transform
        );

        playerScript = plyerObj.GetComponent<OOPPlayer>();
        if (playerScript != null)
            playerScript.InitializePlayer(currentLevelData);

        // ================= ENEMY =================
        foreach (Vector2Int pos in currentLevelData.enemyPositions)
        {
            GameObject enemyObj = PlaceObject(pos.x, pos.y, enemyPrefab[0], currentMapContainer.transform);

            PoliceVision vision = enemyObj.GetComponentInChildren<PoliceVision>();
            if (vision != null)
                vision.InitializeVision(currentLevelData.policeMoveSpeed);

            OOPEnemy enemyScript = enemyObj.GetComponent<OOPEnemy>();
            if (enemyScript != null)
                EnemysOnMap.Add(enemyScript);
        }

        // ================= OBSTACLE =================
        foreach (Vector2 pos in currentLevelData.obstaclePositions)
        {
            if (obstaclePrefabs.Length > 0)
                PlaceObject((int)pos.x, (int)pos.y, obstaclePrefabs[0], currentMapContainer.transform);
        }

        // ================= LASER =================
        foreach (Vector2 pos in currentLevelData.laserPositions)
        {
            if (laserPrefab.Length > 0 && laserPrefab[0] != null)
            {
                GameObject laserObj = PlaceObject((int)pos.x, (int)pos.y, laserPrefab[0], currentMapContainer.transform);
                laserObj.tag = "Laser";
            }
        }

        // ================= KEY =================
        foreach (Vector2Int pos in currentLevelData.keyPositions)
        {
            PlaceObject(pos.x, pos.y, keyPrefab, currentMapContainer.transform);
        }

        // ================= EXIT =================
        PlaceObject(
            (int)currentLevelData.goalPosition.x,
            (int)currentLevelData.goalPosition.y,
            Exit,
            currentMapContainer.transform
        );

        // ================= CAMERA FIX (เพิ่มตรงนี้) =================
        CameraCenter cam = Camera.main?.GetComponent<CameraCenter>();

        if (cam != null)
        {
            cam.CenterCameraOnMap(
                currentLevelData.rows,
                currentLevelData.cols
            );
        }
    }

    public void ClearMap()
    {
        OOPPlayer oldPlayer = FindAnyObjectByType<OOPPlayer>();
        if (oldPlayer != null) Destroy(oldPlayer.gameObject);

        if (currentMapContainer != null)
            Destroy(currentMapContainer);

        currentMapContainer = null;
        EnemysOnMap.Clear();
        mapdata = null;
    }

    public Identity GetMapData(int x, int y)
    {
        if (mapdata == null) return null;
        if (x < 0 || x >= mapdata.GetLength(0)) return null;
        if (y < 0 || y >= mapdata.GetLength(1)) return null;
        return mapdata[x, y];
    }

    public GameObject PlaceObject(int x, int y, GameObject prefab, Transform parent)
    {
        if (prefab == null) return null;

        GameObject obj = Instantiate(prefab, new Vector3(x, y, 0), Quaternion.identity);
        obj.transform.parent = parent;

        Identity identity = obj.GetComponent<Identity>();
        if (identity != null)
        {
            identity.mapGenerator = this;
            identity.SetUP();

            if (mapdata != null &&
                x >= 0 && x < mapdata.GetLength(0) &&
                y >= 0 && y < mapdata.GetLength(1))
            {
                mapdata[x, y] = identity;
            }
        }

        Collider2D col = obj.GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = true;

        return obj;
    }
}