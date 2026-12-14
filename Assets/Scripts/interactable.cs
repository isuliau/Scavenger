using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] protected GameObject prompt;
    protected InventoryOpenAndClose screens;
    public virtual bool CanInteract => true;

    public abstract void Interact();

    protected virtual void Awake()
    {
        screens = GameObject.Find("CanvasInventory").GetComponent<InventoryOpenAndClose>();
        if (prompt == null && transform.childCount > 0) prompt = transform.GetChild(0).gameObject;
        if (prompt != null) prompt.SetActive(false);
    }

    public virtual void ShowPrompt(bool show)
    {
        if (prompt != null) prompt.SetActive(show);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag != "Player") return;
        var interactor = collision.GetComponentInParent<PlayerInteractor>();
        if (interactor != null) interactor.Register(this);
    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag != "Player") return;
        var interactor = collision.GetComponentInParent<PlayerInteractor>();
        if (interactor != null) interactor.Unregister(this);
    }
}