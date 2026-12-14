using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class accept : MonoBehaviour, IPointerClickHandler
{
   public itemSlot buyslot;
   public Money money;
    private int sellvalue;
    private float mult;
    public void OnPointerClick(PointerEventData eventData)
    {


         if(eventData.button != PointerEventData.InputButton.Left) return;
        if(buyslot.itemName == "Wood") mult = 2;
        else if(buyslot.itemName == "Stone") mult = 1;
        else if(buyslot.itemName == "Coal") mult = 1.5f;
        else if(buyslot.itemName == "Hellshard") mult = 10;
        else if(buyslot.itemName == "Pickaxe") mult = 9;
        else if(buyslot.itemName == "Axe") mult = 9;
        else if(buyslot.itemName == "StoneAxe") mult = 30;
        else if(buyslot.itemName == "StonePickaxe") mult = 30;
        else mult = 1;
        sellvalue = Mathf.RoundToInt(mult*buyslot.quantity);
        money.money = money.money + sellvalue;
        money.SetMoney();
        buyslot.itemName = string.Empty;
        buyslot.itemsprite = buyslot.blank;
        buyslot.quantity = 0; 
        buyslot.RefreshUI();
        buyslot.quantitytext.enabled = false; 
    }
}
