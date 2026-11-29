using System.Collections;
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

    [SerializeField] private float health;
    [SerializeField] private float bodyDamage;
    //makes an angle from the line between the mouse and the center of the screen
    //turns the player to face that angle
    private void PlayerRotateTowardsMouse()
    {
        mousePos = mouseAction.ReadValue<Vector2>();
        startingScreenPos = mainCamera.WorldToScreenPoint(transform.position);
        mousePos.x -= startingScreenPos.x;
        mousePos.y -= startingScreenPos.y;
        float angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0,0,angle));
    }
    //makes a bullet object. Bullets handle their movement on their own
    private void Shoot()
    {
        Instantiate(Resources.Load("Bullet"), transform.position, transform.rotation);
    }
    //Basic movement tied to speed value only
    private void Move()
    {
        moveVector = new Vector3(moveVal.x,moveVal.y,0);
        transform.position += moveVector.normalized * speed * Time.deltaTime;
    }
    //Potential movement function with forces but im too dumb to get it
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
    // Sets InputActions and gets gameobjects & components
    void Start()
    {   
        moveAction = InputSystem.actions.FindAction("Move");
        mouseAction = InputSystem.actions.FindAction("MouseMove");
        shootAction = InputSystem.actions.FindAction("Attack");
        playerRigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    // handles updating values and calls non physics related functions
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
    //once per frame.
    // handles physics related stuff
    void FixedUpdate()
    {
        
    }
    IEnumerator damage(Collision2D collision)
    {
        yield return new WaitForSeconds(Time.deltaTime*5);
        Enemy enemyCS = collision.gameObject.GetComponent<Enemy>();
        enemyCS.TakeDamage(bodyDamage);
        

    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            StartCoroutine(damage(collision));
        }
    }
}
