using TMPro;
using UnityEngine;

public class BuyNewIsland : Interactable
{
    public MakeIsland makeIsland;
    public int direction;
    public Money money;
    public int price;

    protected override void Awake()
    {
        base.Awake();
        makeIsland = GameObject.Find("IslandBuilder").GetComponent<MakeIsland>();
        money = GameObject.Find("CanvasInventory").transform.GetChild(4).GetComponent<Money>();
    }

    public override void ShowPrompt(bool show)
    {
        base.ShowPrompt(show);
        if (show && prompt != null)
            prompt.transform.GetChild(1).GetComponent<TextMeshPro>().text = price.ToString();
    }

    public override void Interact()
    {
        if (money.money < price) return;
        money.money -= price;
        money.SetMoney();
        makeIsland.MakeExtension(transform, direction);
        Destroy(gameObject);
    }

    public void Remove()
    {
        Destroy(gameObject);
    }
}