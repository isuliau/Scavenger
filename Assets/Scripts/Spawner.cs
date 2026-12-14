using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Spawner : MonoBehaviour
{
    public Tilemap Tilemap;          
    public GameObject[] defaultSpawnables;
    public Dictionary<Vector3Int, GameObject[]> spawnTable = new Dictionary<Vector3Int, GameObject[]>();
    public float spawnInterval;       
    Vector3Int cellPosition;
    BoundsInt bounds;
    
    private int chooseThingToSpawn;

    public List<Vector3Int> validTilePositions = new List<Vector3Int>();

    private void Start()
    {
        SaveAllTiles();
        
        StartCoroutine(repeatcallRandomTile());
        for(int i = 0; i < 5; i++) RandomTile();
    }
    
    private void SaveAllTiles()
    {
        validTilePositions.Clear();
        bounds = Tilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (Tilemap.HasTile(pos)) 
            {
                validTilePositions.Add(pos);
            }
        }
        validTilePositions.Remove(new Vector3Int(4,0,0));
        validTilePositions.Remove(new Vector3Int(-4,0,0));
        validTilePositions.Remove(new Vector3Int(0,4,0));
        validTilePositions.Remove(new Vector3Int(0,-4,0));
    }
public IEnumerator repeatcallRandomTile()
    {
        RandomTile();
        yield return new WaitForSeconds(spawnInterval);
        StartCoroutine(repeatcallRandomTile());
    }
    public void RandomTile()
{
    if (validTilePositions.Count == 0) return;

    int randomIndex = UnityEngine.Random.Range(0, validTilePositions.Count);
    cellPosition = validTilePositions[randomIndex];
    validTilePositions.RemoveAt(randomIndex);
    UnityEngine.Vector3 spawnPos = Tilemap.GetCellCenterWorld(cellPosition) + UnityEngine.Vector3.up * 0.25f;
    if (!spawnTable.TryGetValue(cellPosition, out GameObject[] pool) || pool == null || pool.Length == 0)
        pool = defaultSpawnables;
    if (pool == null || pool.Length == 0) return;
    GameObject prefab = pool[UnityEngine.Random.Range(0, pool.Length)];
    GameObject clone = Instantiate(prefab, spawnPos, UnityEngine.Quaternion.identity);
    clone.SetActive(true);
}
}