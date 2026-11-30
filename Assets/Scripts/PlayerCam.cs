using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] private Vector3 newCamPosition;
    [SerializeField] private float speed;
    [SerializeField] private float disToPlayerMax;
    private float disToPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        speed = Mathf.Clamp(speed,6,10);
        playerPosition = player.transform.position;
        newCamPosition = new Vector3(playerPosition.x, playerPosition.y, transform.position.z);
        disToPlayer = Vector2.Distance(newCamPosition, transform.position);
        if(disToPlayer > disToPlayerMax)
        {
            transform.position = Vector3.MoveTowards(transform.position,newCamPosition,speed*Time.deltaTime);
        }
        else if(disToPlayer < disToPlayerMax)
        {
            transform.position = Vector3.MoveTowards(transform.position,newCamPosition,(speed-3)*Time.deltaTime);
        }
    }
}
