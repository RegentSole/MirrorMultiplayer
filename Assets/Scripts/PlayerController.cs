using Mirror;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Shooting")]
    public float shootRange = 10f;
    public float shootCooldown = 0.5f;
    private float nextShootTime;
    public LayerMask shootableMask;

    [SyncVar] public bool canControl = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isLocalPlayer || !canControl) return;

        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (Input.GetButtonDown("Fire1") && Time.time >= nextShootTime)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            Vector2 direction = (mousePos - transform.position).normalized;
            CmdShoot(direction);
            nextShootTime = Time.time + shootCooldown;
        }
    }

    void FixedUpdate()
    {
        if (!isLocalPlayer || !canControl) return;
        rb.linearVelocity = moveInput * moveSpeed;   // 🔁 Исправлено
    }

    [Command]
    void CmdShoot(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, shootRange, shootableMask);
        if (hit.collider != null)
        {
            PlayerHealth target = hit.collider.GetComponent<PlayerHealth>();
            if (target != null && target != GetComponent<PlayerHealth>())
            {
                target.TakeDamage(1);
            }
        }
        RpcOnShoot(direction);
    }

    [ClientRpc]
    void RpcOnShoot(Vector2 direction)
    {
        Debug.DrawRay(transform.position, direction * shootRange, Color.red, 0.1f);
    }
}