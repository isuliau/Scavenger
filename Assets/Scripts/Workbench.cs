using UnityEngine;

public class Workbench : Interactable
{
    public BuildManager buildManager;
    public override bool CanInteract => !buildManager.isBuild;

    protected override void Awake()
    {
        base.Awake();
        buildManager = GameObject.Find("BuildManager").GetComponent<BuildManager>();
    }

    public override void Interact()
    {
        screens.Open(ScreenType.Workbench);
    }
}