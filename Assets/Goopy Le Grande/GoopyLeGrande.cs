using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoopyLeGrande : MonoBehaviour
{
    private Rigidbody2D rigidbody2D;
    public float jumpForce = 20.0f;
    public float jumpUpForce = 20.0f;
    public float jumpInterval = 3.0f;
    public Transform leftLimit;
    public Transform rightLimit;
    private bool isMovingRight = false; // Start by moving to the left
    private float lastJumpTime;

    public Transform player; // 拖入玩家对象
    private Animator animator;
    private bool facingRight = true;

    public float punchDistance = 1f;
    public float flashDuration = 0.1f;
    private SpriteRenderer spriteRenderer;

    private void Start(){
        rigidbody2D = GetComponent<Rigidbody2D>();
        rigidbody2D.mass = 100f; // 增强抗推力
        rigidbody2D.linearDamping = 10f;  // 增强抗推力
        rigidbody2D.sharedMaterial = new PhysicsMaterial2D() { friction = 1f, bounciness = 0f };
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        lastJumpTime = Time.time;
        animator = GetComponent<Animator>();
        animator.Play("EnemyAnimation");
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update(){
        if (player == null) return;

        Vector2 directionToPlayer = player.position - transform.position;

        // 始终朝向玩家（默认朝左，玩家在右侧时才翻转）
        if (directionToPlayer.x > 0 && !facingRight)
        {
            facingRight = true;
            Flip();
        }
        else if (directionToPlayer.x < 0 && facingRight)
        {
            facingRight = false;
            Flip();
        }

        // 动画状态优先级：air down/up > punch/punch turn
        Animator playerAnim = player.GetComponent<Animator>();
        if (playerAnim != null)
        {
            if (playerAnim.GetBool("isDucking"))
            {
                animator.Play("air down");
                return;
            }
            else if (playerAnim.GetCurrentAnimatorStateInfo(0).IsName("jump"))
            {
                if (animator.GetCurrentAnimatorStateInfo(0).IsName("air up"))
                {
                    animator.Play("up to down");
                }
                else
                {
                    animator.Play("air up");
                }
                return;
            }
        }

        // 始终靠近玩家
        float distanceToPlayer = Mathf.Abs(directionToPlayer.x);
        if (distanceToPlayer > punchDistance)
        {
            Jump();
        }
        else
        {
            // 修复punch动画不播放的问题，添加动画状态判断，避免被其他动画覆盖
            if (
                !animator.GetCurrentAnimatorStateInfo(0).IsName("punch") &&
                !animator.GetCurrentAnimatorStateInfo(0).IsName("punch turn") &&
                !animator.GetCurrentAnimatorStateInfo(0).IsName("air down") &&
                !animator.GetCurrentAnimatorStateInfo(0).IsName("air up") &&
                !animator.GetCurrentAnimatorStateInfo(0).IsName("up to down")
            )
            {
                if (directionToPlayer.y > 1f)
                    animator.Play("punch turn");
                else
                    animator.Play("punch");
            }
        }
    }

    private bool IsGrounded()
    {
        return Mathf.Abs(rigidbody2D.linearVelocity.y) < 0.1f;
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void Jump(){
        if (Time.time - lastJumpTime >= jumpInterval){
            float moveDirection = facingRight ? 1f : -1f;
            Vector2 jumpForceVector = new Vector2(moveDirection, jumpUpForce).normalized * jumpForce;
            rigidbody2D.AddForce(jumpForceVector, ForceMode2D.Impulse);
            lastJumpTime = Time.time;
        }
    }

    public void TakeDamage()
    {
        StartCoroutine(FlashDamage());
    }

    private IEnumerator FlashDamage()
    {
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = new Color(1, 1, 1, 0.3f); // 半透明
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            TakeDamage();
            Destroy(collision.gameObject);
        }
    }
}
