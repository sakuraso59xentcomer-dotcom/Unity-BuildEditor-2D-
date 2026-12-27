// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example player movement. Build Editor only needs the player position.
// Use your own implementation in your project.

using UnityEngine;
using Unity.Scripting.LifecycleManagement;
[RequireComponent(typeof(Rigidbody2D))]
public partial class Player : MonoBehaviour
{
    [AutoStaticsCleanup]public static Player Instance; 
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Instance = this;
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(x, y).normalized;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
