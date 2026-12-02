using UnityEngine;

public class teleporter : MonoBehaviour
{

    [SerializeField] GameObject TeleportDestination, player;

    private Vector3 teleportCoords;
    private Rigidbody _rb;

    private bool isTeleporting = false;


    void Start()
    {

        teleportCoords = TeleportDestination.transform.position;
        player = GameObject.Find("player");
        _rb = player.GetComponent<Rigidbody>();

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player && !isTeleporting)
        {
            _rb.position = teleportCoords;
            _rb.linearVelocity = Vector3.zero;
            isTeleporting = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
            isTeleporting = false;
    }
}