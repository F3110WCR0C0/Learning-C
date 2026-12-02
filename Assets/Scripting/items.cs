using UnityEngine;
using System.Collections;

public class items : MonoBehaviour
{
    [SerializeField] bool rotate = true, randomiseStart = true, bob = true;
    [SerializeField] float degreesPerSecond = 90f, bobHeight = 0.25f, bobSpeed = 1f, volume = 1f;
    [SerializeField] AudioClip audio;

    private Vector3 _startPosition;

    private float _timeOffset;

    public game GameManager;
    public ItemType itemType;
    public int HealthRestore = 10;
    public float RespawnTime = 15f;

    public enum ItemType
    {
        Coin,
        Health
    }

    void Start()
    {
        _startPosition = transform.localPosition;

        if (randomiseStart) 
            _timeOffset = Random.Range(10f, 90f);

        GameManager = GameObject.Find("gameManager").GetComponent<game>();
    }
    
    void Update()
    {
        if (rotate)
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);

        if (bob)
        {
            float offset = Mathf.Sin((Time.time + _timeOffset) * bobSpeed * 2f * Mathf.PI) * bobHeight;
            transform.localPosition = _startPosition + Vector3.up * offset;
        }
    }

    void CollectItem()
    {
        if (itemType == ItemType.Coin)
        {
            GameManager.Items += 1;

            AudioSource.PlayClipAtPoint(audio, transform.position, volume);

            Destroy(gameObject);

        }
        else if (itemType == ItemType.Health)
        {
            GameManager.Health = Mathf.Min(50, GameManager.Health + HealthRestore);

            AudioSource.PlayClipAtPoint(audio, transform.position, volume);

            StartCoroutine(Respawn());

        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "player")
            CollectItem();
    }

    IEnumerator Respawn()
    {
        Collider itemCollider = GetComponent<Collider>();
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        itemCollider.enabled = false;

        foreach (Renderer itemRenderer in renderers)
        {
            itemRenderer.enabled = false;
        }

        yield return new WaitForSeconds(RespawnTime);

        foreach (Renderer itemRenderer in renderers)
        {
            itemRenderer.enabled = true;
        }

        itemCollider.enabled = true;
    }


}