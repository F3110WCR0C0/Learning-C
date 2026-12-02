using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class enemy : MonoBehaviour
{
    [SerializeField] AudioClip Hit;
    [SerializeField] float volume = 1f;
    [SerializeField] private ParticleSystem myParticleSystem;

    private NavMeshAgent _agent;
    private game _gameManager;
    private int _lives = 25, _locationIndex = 0;
    private bool _playerDetected = false;

    public Transform Player, PatrolRoute;
    public GameObject EnemyPrefab, Coin;
    public List<Transform> Locations;

    public int EnemyLives
    {
        get { return _lives; }
        private set
        {
            if (_lives <= 0)
                return;

            _lives = value;

            if (_lives <= 0)
                Die();
        }
    }

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        _gameManager = GameObject.Find("gameManager").GetComponent<game>();
        Player = GameObject.Find("player").transform;

        InitializePatrolRoute();
        MoveToNextPatrolLocation();
    }

    void Die()
    {
        for (int i = 0; i < 2; i++)
        {
            Instantiate(EnemyPrefab, Vector3.zero, transform.rotation);
        }
        Instantiate(Coin, transform.position, Quaternion.Euler(90f, 0f, 0f));
        _gameManager.Points += 50;
        Destroy(gameObject);
    }

    void Update()
    {
        if (_playerDetected)
        {
            _agent.destination = Player.position;
        }
        else if (_agent.remainingDistance < 0.2f && !_agent.pathPending)
        {
            MoveToNextPatrolLocation();
        }
    }

    void MoveToNextPatrolLocation()
    {
        if (Locations.Count == 0)
            return;

        _agent.destination = Locations[_locationIndex].position;
        _locationIndex = (_locationIndex + 1) % Locations.Count;
    }

    void InitializePatrolRoute()
    {
        foreach (Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "player")
            _playerDetected = true;
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "player")
        {
            _playerDetected = false;
            MoveToNextPatrolLocation();
        }

    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "bullet(Clone)")
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(Hit, volume);
            EnemyLives -= 1;
            myParticleSystem.Play();

        }
        if (collision.gameObject.name == "player")
        {
            _gameManager.Health -= 1;
        }
    }
}