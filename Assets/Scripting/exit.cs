
using UnityEngine;

public class exit : MonoBehaviour
{
    [SerializeField] AudioClip audio;
    [SerializeField] float volume = 1f;
    [SerializeField] GameObject ExitPrompt;

    public game GameManager;

    private bool playerNearby = false;

    void Start()
    {
        ExitPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && GameManager.Items >= 500)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                game.GameOver();

                AudioSource.PlayClipAtPoint(
                    audio,
                    transform.position,
                    volume
                );
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "player")
        {
            playerNearby = true;
            ExitPrompt.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "player")
        {
            playerNearby = false;
            ExitPrompt.SetActive(false);
        }
    }
}
