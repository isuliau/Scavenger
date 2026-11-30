using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BuyNewIsland : MonoBehaviour
{
    public MakeIsland makeIsland;
    private bool close;
    public int direction;
        private MovementPlayer player;
    void Awake()
    {
        makeIsland = GameObject.Find("IslandBuilder").GetComponent<MakeIsland>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player"){
        close = true;
        player = collision.GetComponent<MovementPlayer>();
        player.Lock = this;
        gameObject.transform.GetChild(0).gameObject.SetActive(true);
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
        if(close){
        makeIsland.MakeExtension(transform, direction);
         if (player != null) player.Lock = null;  
        Destroy(gameObject);
        }
    }
}
