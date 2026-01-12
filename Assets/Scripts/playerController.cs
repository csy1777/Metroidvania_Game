using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Playables;

public class PlayerController : Entity
{
    //private Rigidbody2D rb;
    //public Animator anim;
    //private BoxCollider2D coll;
    //private SpriteRenderer spRenderer;
    //private WallCheck wc;
    //public bool wallJumping;
    //[SerializeField] private float wallJumpForce;
    //[SerializeField] private float wallxJumpForce;
    public enum PlayerState { idle, run, jump, fall }
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private float dirX;
    private float jumpAddController;
    private bool isJumping;
    private bool doubleJump;
    private bool isDashing;
    [SerializeField] private float currrentMoveSpeed;
    [Header("Attack")]
    [SerializeField] private float comboTimeWindow;
    [SerializeField] private float comboTime=.3f;
    private bool isAttacking;
    private int comboCounter=0;
    [Header("Dash")]
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashSpeed;
    [SerializeField] private float dashTimer;
    [Header("JumpAndFall-Add")]
    [SerializeField] private float jumpAddTime;
    [SerializeField] private float jumpAddForce;
    [SerializeField] private float fallAddForce;
    [Header("DashCool")]
    [SerializeField] private float dashCoolTimer;
    [SerializeField] private float dashCoolDuration;


    protected override void Start()
    {
        base.Start();    
    }
    protected override void Update()
    {
        base.Update(); 
        Dash();
        Jump();
        Move();
        GetPlayerState();
        Attack();
        //WallJump();
        dashTimer -= Time.deltaTime;
        dashCoolTimer -= Time.deltaTime;
        comboTimeWindow -= Time.deltaTime; 

    }
    //private bool IsGrounded()
    //{
    //    return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.2f, jumpableGround);
    //}
    private void GetPlayerState()
    {
        anim.SetBool("isDashing", isDashing);
        anim.SetInteger("state", (int)GetMoveState());
        anim.SetBool("isAttacking", isAttacking);
        anim.SetInteger("comboCounter", comboCounter);
    }


    private void Dash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCoolTimer < 0)
        {
            dashAbility();
        }
        else if (dashTimer <= 0)
            isDashing = false;

    }

    private void dashAbility()
    {
        if (!isAttacking)
        {
            dashTimer = dashDuration;
            isDashing = true;
            dashCoolTimer = dashCoolDuration;
        }
    }

    //private void WallJump()
    //{
    //    if (wc.inWall && !isGrounded)
    //    {
    //        rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -2f, float.MaxValue));
    //        if (Input.GetButtonDown("Jump"))
    //        {
    //            // 关键修改：根据角色Y轴旋转角度，判断墙跳X方向（朝右旋转0度→向左跳；朝左旋转180度→向右跳）
    //            float jumpDirX = transform.rotation.eulerAngles.y == 0 ? -wallxJumpForce : wallxJumpForce;
    //            // 使用计算出的方向，而非固定wallJumpForce
    //            rb.velocity = new Vector2(jumpDirX, wallJumpForce * 1.2f);
    //            doubleJump = true;
    //        }
    //    }
    //}
    private void Jump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isJumping = true;
            jumpAddController = 0;
            doubleJump = true;
        }
        if (Input.GetButtonDown("Jump") && doubleJump && !isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce - 2);
            isJumping = true;
            jumpAddController = 0;
            doubleJump = false;
            //anim.SetTrigger("isDoubleJump");
        }
        if (Input.GetButtonUp("Jump"))
        {
            isJumping = false;
        }
        Jumping();
    }

    private void Jumping()
    {
        if (isJumping)
        {
            jumpAddController += Time.deltaTime;
            if (jumpAddController < jumpAddTime)
            {
                rb.velocity += new Vector2(0, -Physics2D.gravity.y * Time.deltaTime * jumpAddForce);
            }
            else
            {
                isJumping = false;
            }

        }
        if (!isJumping && !isGrounded)
        {
            rb.velocity -= new Vector2(0, -Physics2D.gravity.y * Time.deltaTime * fallAddForce);
        }
    }

    private void Move()
    {
        dirX = Input.GetAxisRaw("Horizontal");
            currrentMoveSpeed = moveSpeed;
            rb.velocity = new Vector2(dirX * currrentMoveSpeed, rb.velocity.y);
        if(isAttacking)
        {
            rb.velocity = new Vector2(0, 0);
        }
        if (dashTimer > 0)
        {
            float dashDirX = dirX == 0 ? (transform.rotation.eulerAngles.y == 0 ? 1 : -1) : dirX;
            rb.velocity = new Vector2(dashDirX * dashSpeed, rb.velocity.y);
        }

    }
    private void Attack()
    {
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            startAttackEvent();
        }
    }

    private void startAttackEvent()
    {
        if (!isGrounded)
            return;
        if (comboTimeWindow < 0)
        {
            comboCounter = 0;
        }
        isAttacking = true;
        comboTimeWindow = comboTime;
    }

    public void AttackOver()
    {
        isAttacking = false;
        comboCounter++;
        if(comboCounter>1)
        {
            comboCounter = 0;
        }
    }
    public  PlayerState GetMoveState()
    {
        PlayerState state = PlayerState.idle;
        if (isDashing)
        {
            return state;
        }
        if (rb.velocity.x > 0f)
        {
            state = PlayerState.run;
            //spRenderer.flipX = false;
            transform.rotation = Quaternion.Euler(0, 0, 0);

        }
        else if (rb.velocity.x < 0f)
        {
            state = PlayerState.run;
            // spRenderer.flipX = true;
            transform.rotation = Quaternion.Euler(0, 180, 0);

        }
        else
        {
            state = PlayerState.idle;
        }
        if (rb.velocity.y > .1f)
        {
            state = PlayerState.jump;
        }
        else if (rb.velocity.y < -.1f)
        {
            state = PlayerState.fall;

        }

        return state;
    }
}
