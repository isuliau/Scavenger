using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;


public class MakeIsland : MonoBehaviour
{
   public Tilemap tilemap;
   public List<Biome> biomes;
   public Tilemap water; public TileBase waterBase;
    public Vector3Int cellPosition;
       public Spawner spawner;
       Biome biome, nextBiome; 
    public int n;
     public GameObject lockPrefab;   
    private Vector3Int lockposition;
    public Sprite lockhorns;
public int xMin, yMin, opposite, islands,price;
float originalspawninterval;
    // direction 1 = u 2 = d 3 = r 4 = l
    void Start()
    {
        originalspawninterval=spawner.spawnInterval;
        price = lockPrefab.GetComponent<BuyNewIsland>().price;
    }
    public void MakeExtension(Transform Lockposition, int direction)
    {
        lockposition = tilemap.WorldToCell(Lockposition.position);
        islands++; 
        spawner.spawnInterval =  originalspawninterval/islands; 
        switch (direction)
        {
            case 1: xMin = lockposition.x - n/2; yMin = lockposition.y+1; break;
            case 2: xMin = lockposition.x - n/2; yMin = lockposition.y-n; break;
            case 3: xMin = lockposition.x + 1; yMin = lockposition.y- n/2; break;
            case 4: xMin = lockposition.x - n; yMin = lockposition.y- n/2; break;
        }
        biome = Pickbiome(islands);
        nextBiome = Pickbiome(islands + 1); 
price = Mathf.RoundToInt(price * 1.2f);
for (int x = -5; x < n+5; x++)for (int y = -5; y < n+5; y++){if (!IsLand(new Vector3Int(xMin + x, yMin + y, 0)))water.SetTile(new Vector3Int(xMin + x, yMin + y, 0), waterBase);}
for (int x = 0; x < n; x++)
    for (int y = 0; y < n; y++)
    {
        cellPosition = new Vector3Int(xMin + x, yMin + y, 0);
        water.SetTile(cellPosition, null);
        biome.tilemap.SetTile(cellPosition, biome.tile);
        spawner.validTilePositions.Add(cellPosition);
        spawner.spawnTable[cellPosition] = biome.resources;   
    }

Locks(xMin, yMin, direction);
RemoveBlockedLocks();
SetPrice();
}
bool IsLand(Vector3Int cell)
{
    foreach (var b in biomes)
        if (b.tilemap.HasTile(cell)) return true;
    return false;
}
Biome Pickbiome(int islandNumber)
{
    int index = islandNumber - 1;
    foreach (var b in biomes)
    {
        if (index < b.islandCount) return b;
        index -= b.islandCount;
    }
    return biomes[biomes.Count - 1];
}

     public void Locks(int xMin, int yMin, int cameFrom)
    {
        int xMax = xMin + n - 1;
        int yMax = yMin + n - 1;
        int cx = (xMin + xMax) / 2;
        int cy = (yMin + yMax) / 2;
    if(cameFrom % 2 == 1) opposite = cameFrom + 1;
    else opposite = cameFrom - 1;

        if (opposite != 1) PlaceLock(new Vector3Int(cx, yMax, 0), new Vector3Int(cx, yMax + 1, 0), 1); spawner.validTilePositions.Remove(new Vector3Int(cx, yMax, 0));
        if (opposite != 2) PlaceLock(new Vector3Int(cx, yMin, 0), new Vector3Int(cx, yMin - 1, 0), 2); spawner.validTilePositions.Remove(new Vector3Int(cx, yMin, 0));
        if (opposite != 3) PlaceLock(new Vector3Int(xMax, cy, 0), new Vector3Int(xMax + 1, cy, 0), 3); spawner.validTilePositions.Remove(new Vector3Int(xMax, cy, 0));
        if (opposite != 4) PlaceLock(new Vector3Int(xMin, cy, 0), new Vector3Int(xMin - 1, cy, 0), 4); spawner.validTilePositions.Remove(new Vector3Int(xMin, cy, 0));
         
    }
    private void PlaceLock(Vector3Int edgeCell, Vector3Int outsideCell, int direct)
{
    if (IsLand(outsideCell)) return;
    Vector3 worldPos = tilemap.GetCellCenterWorld(edgeCell);
    spawner.validTilePositions.Remove(tilemap.WorldToCell(worldPos));
    GameObject newLock = Instantiate(lockPrefab, worldPos, Quaternion.identity);
    newLock.GetComponent<BuyNewIsland>().direction = direct;
}
    
  private void RemoveBlockedLocks()
{
    foreach (BuyNewIsland l in FindObjectsByType<BuyNewIsland>(FindObjectsSortMode.None))
    {
        Vector3Int cell = tilemap.WorldToCell(l.transform.position);
        Vector3Int outside = cell;
        l.GetComponent<SpriteRenderer>().sprite = nextBiome.lockSprite;
        switch (l.direction)
        {
            case 1: outside += Vector3Int.up;    break;
            case 2: outside += Vector3Int.down;  break;
            case 3: outside += Vector3Int.right; break;
            case 4: outside += Vector3Int.left;  break;
        }
        if (IsLand(outside))
        {
            spawner.validTilePositions.Add(cell);
            l.Remove();
        }
    }
}
private void SetPrice()
{
    foreach (BuyNewIsland l in FindObjectsByType<BuyNewIsland>(FindObjectsSortMode.None))
    {
        l.price = price;
    }
    
}
}
[System.Serializable]
public class Biome
{
    public string name;
    public Tilemap tilemap;
    public TileBase tile;
    public Sprite lockSprite;
    public GameObject[] resources;
    public int islandCount = 5;  
}