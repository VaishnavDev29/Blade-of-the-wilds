using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{

    public Text coinText;
    public int CurrentCoin = 0;
    public int maxHealth = 3;
    public Text health;
    public Animator animator;
    public Rigidbody2D rd;
    public float JumpHeight = 6f;
    public bool isGround = true;
    private float movement;
    public float moveSpeed = 5f;
    private bool facingRight = true;


    public Transform attackPoint;
    public float attackRadius = 1f;
    public LayerMask attackLayer;


    
    void Start()
    {
        rd = this.GetComponent<Rigidbody2D>();
        animator = this.GetComponent<Animator>();
    }

   
    void Update()
    {
        if(maxHealth<=0)
        {
          
            Die();
        }

        coinText.text = CurrentCoin.ToString();

        health.text = maxHealth.ToString();


        movement = Input.GetAxis("Horizontal");

        if (movement < 0f && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0f && facingRight == false)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }
        if (Input.GetKey(KeyCode.Space) && isGround)
        {
            Jump();
            isGround = false;
            animator.SetBool("Jump", true);
            
        }
        if (Mathf.Abs(movement) > 0f)
        {
            animator.SetFloat("Run", 1f);
        }
        else if (movement <.1f)
        {
            animator.SetFloat("Run", 0f);
        }
        if(Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }

    }
    private void FixedUpdate()
    {
        transform.position += new Vector3(movement, 0f, 0f) * Time.fixedDeltaTime * moveSpeed;
    }

    void Jump()
    {
        rd.AddForce(new Vector2(0f, JumpHeight), ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ground")
        {
            isGround = true;
            animator.SetBool("Jump", false);
        }
    }

    public void Attack()
    {
       Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        if(collInfo)
        {
            if(collInfo.gameObject.GetComponent<EnemyController>() !=null)
            {
                collInfo.gameObject.GetComponent<EnemyController>().TakeDamage(1);

            }

        }
    }

     void OnDrawGizmosSelected()
    {
        if (attackPoint==null)
        {
            return;
        }
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);

    }

    public void TakeDamage(int damage)
    {

        if(maxHealth<=0)
        {
            return;
        }

        maxHealth -= damage;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
       if(other.gameObject.tag == "Coin")
        {
            CurrentCoin++;
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collected");
            Destroy(other.gameObject, 1f);

        }
       if(other.gameObject.tag=="VictoryPoint")
        {
            FindObjectOfType<LevelManager>().LoadLevel();
        }
    }

    void Die()
    {
        Debug.Log("player Died.");
        FindObjectOfType<GameManager>().isGameActive = false;
        Destroy(this.gameObject);
    }
}
