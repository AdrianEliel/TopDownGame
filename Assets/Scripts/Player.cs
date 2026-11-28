using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    private Rigidbody2D playerRigidbody;
    private InputAction moveAction;
    private InputAction mouseAction;
    private InputAction shootAction;
    [SerializeField] Camera mainCamera;

    [SerializeField] private float speed;
    [SerializeField] private Vector2 moveVal;
    [SerializeField] private Vector3 moveVector;
    [SerializeField] private Vector2 accelForce;
    [SerializeField] private Vector2 mousePos;
    [SerializeField] private Vector2 startingScreenPos;

    private void PlayerRotateTowardsMouse()
    {
        mousePos = mouseAction.ReadValue<Vector2>();
        startingScreenPos = mainCamera.WorldToScreenPoint(transform.position);
        mousePos.x -= startingScreenPos.x;
        mousePos.y -= startingScreenPos.y;
        float angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0,0,angle));
    }

    private void Shoot()
    {
        Instantiate(Resources.Load("Bullet"), transform.position, transform.rotation);
    }

    private void Move()
    {
        moveVector = new Vector3(moveVal.x,moveVal.y,0);
        transform.position += moveVector.normalized * speed * Time.deltaTime;
    }

    private void PhysicsMove()
    {
        playerRigidbody.AddForce(accelForce, ForceMode2D.Force);
        playerRigidbody.linearVelocity = Vector2.ClampMagnitude(playerRigidbody.linearVelocity, speed);
        if (moveVal.normalized.magnitude == 0)
        {
            playerRigidbody.AddForce(-playerRigidbody.linearVelocity * 15, ForceMode2D.Force);
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        moveAction = InputSystem.actions.FindAction("Move");
        mouseAction = InputSystem.actions.FindAction("MouseMove");
        shootAction = InputSystem.actions.FindAction("Attack");
        playerRigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveVal = moveAction.ReadValue<Vector2>();
        accelForce = moveVal.normalized * speed;
        
        Move();
        PlayerRotateTowardsMouse();

        if (shootAction.triggered)
        {
            Shoot();
        }
    }

    void FixedUpdate()
    {
        
    }
}
