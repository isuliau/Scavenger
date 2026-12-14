using System.Collections.Generic;
using UnityEngine;


public class PlayerInteractor : MonoBehaviour
{
    private readonly List<Interactable> nearby = new List<Interactable>();
    private Interactable current;
    private InventoryOpenAndClose screens;

    void Awake()
    {
        screens = GameObject.Find("CanvasInventory").GetComponent<InventoryOpenAndClose>();
    }

    public void Register(Interactable i)
    {
        if (!nearby.Contains(i)) nearby.Add(i);
    }

    public void Unregister(Interactable i)
    {
        nearby.Remove(i);
    }

    void Update()
    {
        nearby.RemoveAll(i => i == null); 

        Interactable best = null;
        if (!screens.IsOpen)
        {
            float bestDist = float.MaxValue;
            foreach (Interactable i in nearby)
            {
                if (!i.CanInteract) continue;
                float d = ((Vector2)i.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = i; }
            }
        }

        if (best == current) return;
        if (current != null) current.ShowPrompt(false);
        current = best;
        if (current != null) current.ShowPrompt(true);
    }

    public void Interact()
    {
        if (screens.IsOpen) return;
        if (current != null && current.CanInteract) current.Interact();
    }
}