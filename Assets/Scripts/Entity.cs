using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Animator anim;
    protected Rigidbody2D rb;
    protected SpriteRenderer spRenderer;
    protected BoxCollider2D coll;
    protected bool isGrounded;
    protected float facingDir=1;
    protected bool isWallDetected;
    [Header("groundCheck and wallCheck")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected LayerMask jumpableGround;
   protected virtual void Start()
   {
        anim = GetComponent<Animator>();   
        rb = GetComponent<Rigidbody2D>();
        spRenderer = GetComponent<SpriteRenderer>();
        coll = GetComponent<BoxCollider2D>();
    }

   protected virtual void Update()
    {
        collisionCheck();
        if(wallCheck==null)
            wallCheck= transform;
    }
    protected virtual void collisionCheck()
    {
        isGrounded= Physics2D.Raycast(groundCheck.position ,Vector2.down ,groundCheckDistance, jumpableGround);
        isWallDetected=Physics2D.Raycast(wallCheck.position,Vector2.right,wallCheckDistance * facingDir,jumpableGround);
    }
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance));
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x+wallCheckDistance*facingDir, wallCheck.position.y));
    }

    protected virtual void FlipX()
    {
        facingDir = -1*facingDir;
        transform.Rotate(0, 180, 0);
    }
}
