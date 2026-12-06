using TMPro;
using UnityEngine;
public class BuyNewIsland : MonoBehaviour
{
    public MakeIsland makeIsland;
    private bool close;
    public int direction;
        private MovementPlayer player;
        public Money money;
       public int price;
    void Awake()
    {
        makeIsland = GameObject.Find("IslandBuilder").GetComponent<MakeIsland>();
        money = GameObject.Find("CanvasInventory").transform.GetChild(4).GetComponent<Money>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player"){
        close = true;
        player = collision.GetComponent<MovementPlayer>();
        player.Lock = this;
        gameObject.transform.GetChild(0).gameObject.SetActive(true);
        gameObject.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshPro>().text = price.ToString();

        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Player"){
        close = false;
        collision.GetComponent<MovementPlayer>().Lock = null;
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        }
    }
    public void EE()
    {
        if(!close)return;
        if(money.money < price) return;
        money.money = money.money - price;
        money.SetMoney();
        makeIsland.MakeExtension(transform, direction);
         if (player != null) player.Lock = null;  
        Destroy(gameObject);
    }
    public void Remove()
{
    
    if(player != null) {if (player.Lock == this) player.Lock = null;}
    Destroy(gameObject);
}
}
