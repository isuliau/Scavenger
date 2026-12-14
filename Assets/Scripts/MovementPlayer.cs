using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

[RequireComponent(typeof(PlayerInteractor))]
public class MovementPlayer : MonoBehaviour
{
    [SerializeField] private float movespeed = 5;
    private Vector2 movement;
    private InputAction moveAction;
    private Animator anim;
    public InventoryManager inventoryManager;
    private int slot;
    private Rigidbody2D rb;
    private PlayerInteractor interactor;

    void Awake()
    {
        moveAction = GetComponent<PlayerInput>().actions.FindAction("Movement/Move", true);
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        interactor = GetComponent<PlayerInteractor>();
    }

    void Update()
    {
        movement = moveAction.ReadValue<Vector2>();
        anim.SetFloat("X", movement.x);
        anim.SetFloat("Y", movement.y);
        anim.SetBool("NotMoving", movement == Vector2.zero);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * movespeed * Time.fixedDeltaTime);
    }

    public void OnHotbarKeyPressed(InputAction.CallbackContext context)
    {
        slot = Mathf.RoundToInt(context.ReadValue<float>()) - 1;
        if (slot != -1) inventoryManager.PlayerHotbar(slot);
    }


    public void E(InputAction.CallbackContext context)
{
    if (!context.performed) return;
    interactor.Interact();
}
}
