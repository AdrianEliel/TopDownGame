using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    private Vector2 startingPos;
    //returns true if bullet is too far awat from where it was created
    bool TooFar()
    {
        if (Vector2.Distance(startingPos, transform.position) > 100){return true;}
        return false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right*speed*Time.deltaTime;
        
    }
    //once per frame checks the distance between itself and where it was created
    void FixedUpdate()
    {
        if(TooFar())
        {
            Destroy(gameObject);
        } 
    }

}
