using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] AudioClip Hit;
    [SerializeField] float volume = 1f;

    public Transform Player;

    public GameObject EnemyPrefab;
    public GameObject Coin;

    public Transform PatrolRoute;
    public List<Transform> Locations;

    private int _locationIndex = 0;
    private NavMeshAgent _agent;

    private GameBehaviour _gameManager;

    private int _lives = 25;

    private bool _playerDetected = false;

    public int EnemyLives
    {
        get { return _lives; }
        private set
        {
            _lives = value;
            if (_lives <= 0)
            {
                Instantiate(EnemyPrefab, transform.position * 0, transform.rotation);
                Instantiate(EnemyPrefab, transform.position * 0, transform.rotation);

                Destroy(this.gameObject);
                //Debug.Log("Enemy down.");
            }

            if (_lives == 0)
            {
                Instantiate(Coin, transform.position, transform.rotation);

            }
        }
    }
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        _gameManager = GameObject.Find("gameManager").GetComponent<GameBehaviour>();
        Player = GameObject.Find("Player").transform;

;       InitializePatrolRoute();
        MoveToNextPatrolLocation();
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
        if (other.name == "Player")
        {
            _playerDetected = true;
            //Debug.Log("Enemy detected!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            _playerDetected = false;
            MoveToNextPatrolLocation();
            //Debug.Log("Player out of range, resume patrol");
        }

    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Bullet(Clone)")
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(Hit, volume);
            EnemyLives -= 1;

        }
        if (collision.gameObject.name == "Player")
        {
            _gameManager.Health -= 1;
            //Debug.LogFormat("Health Remaining {0}", _gameManager.Health);
        }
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


}