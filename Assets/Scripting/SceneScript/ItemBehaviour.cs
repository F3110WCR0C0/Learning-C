using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class ItemBehavior : MonoBehaviour
{
    [SerializeField] bool rotate = true;
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] bool bob = true;
    [SerializeField] float bobHeight = 0.25f;
    [SerializeField] float bobSpeed = 1f;
    [SerializeField] bool randomiseStart = true;

    [SerializeField] AudioClip Collect;
    [SerializeField] float volume = 1f;

    Vector3 startPosition;
    float timeOffset;

    public GameBehaviour GameManager;

    void Start()
    {
        startPosition = transform.localPosition;
        if (randomiseStart) { 
                timeOffset = Random.Range(90f, 10f);
    }
        GameManager = GameObject.Find("Game_Manager").GetComponent<GameBehaviour>();

    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Destroy(gameObject);
            GameManager.Items += 1;
            AudioSource.PlayClipAtPoint(Collect, transform.position, volume);
            Debug.Log("Item collected!");
        }
    }

    void Update()
    {
        if (rotate)
        {
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
        }
        if (bob)
        {
            float offset = Mathf.Sin((Time.time + timeOffset) * bobSpeed * 2f * Mathf.PI) * bobHeight;
            transform.localPosition = startPosition + new Vector3(0f, offset, 0f);
        }
    }
}