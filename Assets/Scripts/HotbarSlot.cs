using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using Image = UnityEngine.UI.Image;


public class HotbarSlot : MonoBehaviour, IPointerClickHandler
{
    public string itemName;
    public GameObject cursor;
    private SpriteRenderer CursorspriteRenderer;
   public InventoryManager inventoryManager;
    public int quantity;
    public Sprite itemsprite;
    public Sprite background;
    public Sprite mouse;
    public bool isFull;
    [SerializeField] private TMP_Text quantitytext;
    [SerializeField] private Image itemImage;
    public GameObject panel;
    public bool itemsselected;
    public int maxItems;
    private Vector3 scaleSprite;
    void Start()
    {
      CursorspriteRenderer = cursor.GetComponent<SpriteRenderer>();
    }
    public void AddItem(string itemname, int quantity, Sprite itemsprite)
    {
        itemName = itemname;
        this.quantity += quantity;
        this.itemsprite = itemsprite;
        itemImage.sprite = itemsprite;
        quantitytext.text = this.quantity.ToString();
        quantitytext.enabled = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            Onleftclick();
        }
        if(eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightclick();
             
        }
    }
    public void SetItem(string newName, int newQuantity, Sprite newSprite)
{
    itemName = newName;
    quantity = newQuantity;
    itemsprite = newSprite;

    bool hasItem = quantity > 0;
    if(hasItem)   itemImage.sprite = itemsprite;
    else  itemImage.sprite = background;
    quantitytext.enabled = hasItem;
    if(hasItem)  quantitytext.text = quantity.ToString();
    else quantitytext.text = "";
    
}
    public void Onleftclick()
    {
        
        inventoryManager.DeselectSlots();
        if(itemsselected) {itemsselected = false; return;}
        panel.SetActive(true);
        itemsselected = true;
        RefreshCursor();
    }
    public void OnRightclick()
    {
        if(itemsselected) inventoryManager.DeselectSlots();
        CursorspriteRenderer.sprite = mouse;
        scaleSprite = new Vector3(1, 1, 1);
        cursor.transform.localScale = scaleSprite;
        cursor.GetComponent<Cursor>().breaksTrees = true;
        cursor.GetComponent<Cursor>().damage = 5;
    }
public void RefreshCursor()
    {
    if (itemsprite != background) CursorspriteRenderer.sprite = itemsprite;
    else {CursorspriteRenderer.sprite = mouse; cursor.GetComponent<Cursor>().damage = 2;}
    if (itemName == "Wood") scaleSprite = new Vector3(0.3f, 0.3f, 1);
    else if (itemName == "Stone") scaleSprite = new Vector3(0.2f, 0.2f, 1);
    else if (itemName == "Coal") scaleSprite = new Vector3(0.2f, 0.2f, 1);
    else if (itemName == "Hellshard") {scaleSprite = new Vector3(0.3f, 0.3f, 1);} 
    else if (itemName == "Pickaxe") {scaleSprite = new Vector3(0.3f, 0.3f, 1); cursor.GetComponent<Cursor>().damage = 5;}
    else if (itemName == "Axe") {scaleSprite = new Vector3(0.3f, 0.3f, 1);cursor.GetComponent<Cursor>().damage = 5;} 
    else if (itemName == "StonePickaxe") {scaleSprite = new Vector3(0.3f, 0.3f, 1); cursor.GetComponent<Cursor>().damage = 10;}
    else if (itemName == "StoneAxe") {scaleSprite = new Vector3(0.3f, 0.3f, 1);cursor.GetComponent<Cursor>().damage = 10;} 
    else {scaleSprite = new Vector3(1, 1, 1); cursor.GetComponent<Cursor>().damage = 2;}
    cursor.transform.localScale = scaleSprite;
    if (CursorspriteRenderer.sprite != mouse && itemName != "Axe" && itemName != "StoneAxe") cursor.GetComponent<Cursor>().breaksTrees = false;
    else cursor.GetComponent<Cursor>().breaksTrees = true;
    if (CursorspriteRenderer.sprite == mouse || itemName != "Pickaxe" && itemName != "StonePickaxe")  cursor.GetComponent<Cursor>().breaksRock = false;
    else cursor.GetComponent<Cursor>().breaksRock = true;
    }
}
