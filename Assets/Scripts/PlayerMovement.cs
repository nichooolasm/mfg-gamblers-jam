using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float cooldown;
    Vector2 inputVector;
    float timeSinceShot;
    bool shoot = false;
    private Camera cam;
    private Vector2 mousePos;
    private Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    public void OnMove(InputValue input)
    {
        inputVector = input.Get<Vector2>().normalized;
    }

    public void FixedUpdate()
    {
        mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - cam.transform.position;
        direction = mousePos;
        transform.up = direction;
        Vector2 moveVelocity = inputVector * speed;
        Vector2 position = body.position + moveVelocity * Time.fixedDeltaTime;
        body.MovePosition(position);
        if (shoot && Time.fixedTime - timeSinceShot >= cooldown)
        {
            GameObject clone = Instantiate(bullet, body.transform.position, body.transform.rotation);
            clone.GetComponent<Rigidbody2D>().AddForce(body.transform.up * bulletSpeed, ForceMode2D.Impulse);
            timeSinceShot = Time.fixedTime;
        }
    }

    public void OnShoot()
    {
        Debug.Log("shoot");
        shoot = !shoot;
    }
}
