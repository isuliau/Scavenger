using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;


public class MakeIsland : MonoBehaviour
{
   public Tilemap Tilemap;
   public Tilemap water;
    public Vector3Int cellPosition;
    public TileBase  tileBase;
    public Spawner spawner;
    public int n;
     public GameObject lockPrefab;   
    private Vector3Int lockposition;
    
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
        lockposition = Tilemap.WorldToCell(Lockposition.position);
        islands++; spawner.spawnInterval =  originalspawninterval/islands;
        switch (direction)
        {
            case 1: xMin = lockposition.x - n/2; yMin = lockposition.y+1; break;
            case 2: xMin = lockposition.x - n/2; yMin = lockposition.y-n; break;
            case 3: xMin = lockposition.x + 1; yMin = lockposition.y- n/2; break;
            case 4: xMin = lockposition.x - n; yMin = lockposition.y- n/2; break;
            
        }
        price = Mathf.RoundToInt(price *1.2f);
           for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < n; y++)
            {
                cellPosition = new Vector3Int(xMin + x, yMin + y, 0);
                water.SetTile(cellPosition, null);
                Tilemap.SetTile(cellPosition, tileBase);
                spawner.validTilePositions.Add(cellPosition);
                RemoveBlockedLocks();  
            }
        }

Locks(xMin, yMin, direction);
SetPrice();
}
     public void Locks(int xMin, int yMin, int cameFrom)
    {
        int xMax = xMin + n - 1;
        int yMax = yMin + n - 1;
        int cx = (xMin + xMax) / 2;
        int cy = (yMin + yMax) / 2;
 if(cameFrom % 2 == 1) opposite = cameFrom + 1;
 else opposite = cameFrom - 1;

        if (opposite != 1) PlaceLock(new Vector3Int(cx, yMax, 0), new Vector3Int(cx, yMax + 1, 0), 1);
        if (opposite != 2) PlaceLock(new Vector3Int(cx, yMin, 0), new Vector3Int(cx, yMin - 1, 0), 2);
        if (opposite != 3) PlaceLock(new Vector3Int(xMax, cy, 0), new Vector3Int(xMax + 1, cy, 0), 3);
        if (opposite != 4) PlaceLock(new Vector3Int(xMin, cy, 0), new Vector3Int(xMin - 1, cy, 0), 4);
    }
    private void PlaceLock(Vector3Int edgeCell, Vector3Int outsideCell, int direct)
    {
        if (Tilemap.HasTile(outsideCell)) return;
        Vector3 worldPos = Tilemap.GetCellCenterWorld(edgeCell);
        GameObject newLock = Instantiate(lockPrefab, worldPos, Quaternion.identity);
        newLock.GetComponent<BuyNewIsland>().direction = direct;
    }
    private void RemoveBlockedLocks()
{
    foreach (BuyNewIsland l in FindObjectsByType<BuyNewIsland>(FindObjectsSortMode.None))
    {
        Vector3Int cell = Tilemap.WorldToCell(l.transform.position);
        Vector3Int outside = cell;
        switch (l.direction)
        {
            case 1: outside += Vector3Int.up;    break;
            case 2: outside += Vector3Int.down;  break;
            case 3: outside += Vector3Int.right; break;
            case 4: outside += Vector3Int.left;  break;
        }
        if (Tilemap.HasTile(outside)) l.Remove();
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