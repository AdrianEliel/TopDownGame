using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    private Vector2 startingPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    bool TooFar()
    {
        if (Vector2.Distance(startingPos, transform.position) > 100){return true;}
        return false;
    }
    void Start()
    {
        startingPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right*speed*Time.deltaTime;
        
    }

    void FixedUpdate()
    {
        if(TooFar())
        {
            Destroy(gameObject);
        } 
    }

}
