using UnityEngine;

public enum ScreenType { None, Inventory, Shop, Workbench }

public class InventoryOpenAndClose : MonoBehaviour
{
    public GameObject X;
    public GameObject inventory;
    public GameObject craftscreen;
    public GameObject shopscreen;
    public GameObject esc;              
    public GameObject workshopScreen;
    public Animator animator;
    public HotbarSlot[] hbs;
    public BuildManager buildManager;

    public ScreenType Current { get; private set; } = ScreenType.None;
    public bool IsOpen => Current != ScreenType.None;

    private int lastToggleFrame = -1;

    public void Inventorytoggle()
    {
        if (lastToggleFrame == Time.frameCount) return;
        lastToggleFrame = Time.frameCount;
        if (Current == ScreenType.Shop || Current == ScreenType.Workbench) return;

        if (Current == ScreenType.Inventory) Close();
        else Open(ScreenType.Inventory);
    }


    public void OnInventoryKey(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) Inventorytoggle();
    }

    public void Open(ScreenType type)
    {
        if (type == ScreenType.None) { Close(); return; }
        if (IsOpen) return; 

        Current = type;
        esc.SetActive(false);
        inventory.SetActive(true);
        craftscreen.SetActive(type == ScreenType.Inventory);
        shopscreen.SetActive(type == ScreenType.Shop);
        workshopScreen.SetActive(type == ScreenType.Workbench);

        Time.timeScale = 0f;
        animator.enabled = false;
        AfterChange();
    }

    public void Close()
    {
        if (!IsOpen) return;

        Current = ScreenType.None;
        esc.SetActive(true);
        inventory.SetActive(false);
        craftscreen.SetActive(false);
        shopscreen.SetActive(false);
        workshopScreen.SetActive(false);

        Time.timeScale = 1f;
        animator.enabled = true;
        AfterChange();
    }

    private void AfterChange()
    {
        for (int i = 0; i < hbs.Length; i++)
            if (hbs[i].panel.activeInHierarchy) hbs[i].RefreshCursor();
        if (buildManager.isBuild) buildManager.CancelBuild();
    }

}