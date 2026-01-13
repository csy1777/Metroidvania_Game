using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Skeleton : Entity
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float playerHitDistance;
    [SerializeField] private LayerMask whatIsPlayer;
    private RaycastHit2D isPlayerDetected;
    public   bool isMoving;
    public   bool isAttacking;
    protected override void Start()
    {
        base.Start();
    }
    protected override void Update()
    {

        base.Update();
        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isAttacking", isAttacking);
        GetState();
        if (isPlayerDetected)
        {
            if (isPlayerDetected.distance > 1f)
            {
                rb.velocity = new Vector2(moveSpeed * 1.5f * facingDir, rb.velocity.y);
                isAttacking = false;
            }
            else if(isPlayerDetected.distance < 1f)
            {
                isAttacking = true;
            }
        }
        if (!isGrounded || isWallDetected)
            FlipX();
        Movement();

    }
    protected virtual void GetState()
    {
        if(rb.velocity.x!=0&&!isAttacking)
        {
            isMoving = true;
        }
        if(isAttacking)
        {
            isMoving=false;
        }
    }
    private void Movement()
    {
        if(!isAttacking)
        rb.velocity = new Vector2(facingDir * moveSpeed, rb.velocity.y);
    }

    protected override void collisionCheck()
    {
        base.collisionCheck();
        isPlayerDetected = Physics2D.Raycast(transform.position, Vector2.right, playerHitDistance * facingDir, whatIsPlayer);
    }
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color= Color.blue;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x+ playerHitDistance*facingDir,transform.position.y));
    }
}
