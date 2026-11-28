using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] private Vector3 newCamPosition;
    [SerializeField] private float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        playerPosition = player.transform.position;
        newCamPosition = new Vector3(playerPosition.x, playerPosition.y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position,newCamPosition,speed*Time.deltaTime);
    }
}
