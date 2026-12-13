using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Player : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float crouchSpeed;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float recoil;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Image image;
    [SerializeField] private RawImage healthBar;
    [SerializeField] private GameObject gun;
    [SerializeField] private float cooldown;
    [SerializeField] private float health = 100;
    [SerializeField] private Animator animator;
    Vector2 inputVector;
    float timeSinceShot;
    bool shoot = false;
    private Camera cam;
    private Vector2 mousePos;
    private Vector2 direction;
    private Vector2 dest;
    private float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        speed = walkSpeed;
    }

    public void OnMove(InputValue input)
    {
        inputVector = input.Get<Vector2>().normalized;
    }

    void Update()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene("Lose");
        }
    }

    public void FixedUpdate()
    {
        gun.transform.rotation = Quaternion.Euler(0, 0, gameObject.transform.rotation.z - 40);
        mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - cam.transform.position;
        direction = mousePos;
        transform.up = direction;
        Vector2 moveVelocity = inputVector * speed;
        if(inputVector == new Vector2(0, 0))
        {
            animator.SetBool("isMoving", false);
        } else
        {
            animator.SetBool("isMoving", true);
        }
        dest = body.position + moveVelocity * Time.fixedDeltaTime;
        if (shoot && Time.fixedTime - timeSinceShot >= cooldown)
        {
            GameObject clone = Instantiate(bullet, body.transform.position, body.transform.rotation);
            clone.GetComponent<Rigidbody2D>().AddForce(body.transform.up * bulletSpeed, ForceMode2D.Impulse);
            //recoil //dest -= (Vector2) (body.transform.up * recoil);
            timeSinceShot = Time.fixedTime;
        }
        Vector2 position = Vector2.Lerp(body.position, dest, 0.5f);
        body.MovePosition(position);
    }

    public void OnShoot()
    {
        Debug.Log("shoot");
        shoot = !shoot;
    }

    public void OnSprint(InputValue value)
    {
        if (value.isPressed) {
            speed = sprintSpeed;
        } else
        {
            speed = walkSpeed;
        }
    }
    public void OnCrouch(InputValue value)
    {
        if (value.isPressed) {
            speed = crouchSpeed;
        } else
        {
            speed = walkSpeed;
        }
    }

    public void Damage(float damage)
    {
        Debug.Log("hit");
        health -= damage;
        image.gameObject.GetComponent<Damage>().ShowDamage();
        healthBar.rectTransform.sizeDelta = new Vector2(60, health * 54);
        Debug.Log(health * 54);
        healthBar.rectTransform.anchoredPosition = new Vector2(-900, healthBar.rectTransform.anchoredPosition.y - (damage * 54 / 2));
    }

    public Rigidbody2D getRigidBody()
    {
        return body;
    }

    public void Heal()
    {
        health = 25;
        healthBar.rectTransform.sizeDelta = new Vector2(60, 1350);
        healthBar.rectTransform.anchoredPosition = new Vector2(-900, 0);

    }

}
