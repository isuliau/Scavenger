using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEditor;
using Unity.Mathematics;
using System.Runtime.CompilerServices;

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
private GameObject spawnerr;

// direction 1 = u 2 = d 3 = r 4 = l
    public void MakeExtension(Transform Lockposition, int direction)
    {
        lockposition = Tilemap.WorldToCell(Lockposition.position);
        if(direction == 1){
        for(int x = 0; x<n;x++)
        {
            for (int y = 0; y < n; y++)
            {
                cellPosition = new Vector3Int(x+lockposition.x-n/2, y+lockposition.y+1, 0);
                water.SetTile(cellPosition, null);
                Tilemap.SetTile(cellPosition, tileBase);
                spawner.validTilePositions.Add(cellPosition);
            }
        }
        }
        if (direction == 2)
{
    for (int x = 0; x < n; x++)
    {
        for (int y = 0; y < n; y++)
        {
            cellPosition = new Vector3Int(x + lockposition.x - n / 2, lockposition.y - 1 - y, 0);
            water.SetTile(cellPosition, null);
            Tilemap.SetTile(cellPosition, tileBase);
            spawner.validTilePositions.Add(cellPosition);
        }
    }
}
        if(direction == 3){
        for(int x = 0; x<n;x++)
        {
            for (int y = 0; y < n; y++)
            {
                cellPosition = new Vector3Int(x+lockposition.x+1, y+lockposition.y-n/2, 0);
                water.SetTile(cellPosition, null);
                Tilemap.SetTile(cellPosition, tileBase);
                spawner.validTilePositions.Add(cellPosition);
            }
        }
        }
        if (direction == 4)
{
    for (int x = 0; x < n; x++)
    {
        for (int y = 0; y < n; y++)
        {
            cellPosition = new Vector3Int(lockposition.x - 1 - x, y + lockposition.y - n / 2, 0);
            water.SetTile(cellPosition, null);
            Tilemap.SetTile(cellPosition, tileBase);
            spawner.validTilePositions.Add(cellPosition);
        }
    }
}
spawnerr= Instantiate(spawner.gameObject, new Vector3(0,0,0), quaternion.identity);
for(int p = 0; p<5; p++)
spawnerr.GetComponent<Spawner>().RandomTile();
}
    public void Locks(int position)
    {
        
    }
    
    
}
