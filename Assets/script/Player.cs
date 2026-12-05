using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f; //скорость персонажа
    public float jumpForce = 8F; //сила прыжка
    private Rigidbody2D rb; //физика персонажа
    private float horiz; // передвижение переменная для симейства клавиш
    public Transform groundCheck;
    private float groundCheckadius = 0.1f;
    public LayerMask groundLayer;
    public bool isGround;
    void Start()

    {
        rb = GetComponent<Rigidbody2D>(); //получение физики
    }


    void Update()
    {
        horiz = Input.GetAxis("Horizontal"); //добавили кнопки вправо и влево
        rb.linearVelocity = new Vector2(horiz * speed, rb.linearVelocity.y);
        Flip();
        isGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckadius,groundLayer);
        if (Input.GetKeyDown(KeyCode.Space)&& isGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,jumpForce);
        }
    }
    private void Flip()
    {
        if (horiz > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (horiz < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckadius);
    }





}
