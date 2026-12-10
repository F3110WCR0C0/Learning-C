using TMPro;
using UnityEngine;

public class game : MonoBehaviour
{
    public TextMeshProUGUI HealthText, ItemText, PointsText, TimerText, SurvivalTimeText, PointsFinalText, AmmoText;
    public GameObject EndScreen, hud;

    private int _itemsCollected = 0, _playerHP = 50, _points = 0, _ammo = 30;
    private float _survivalTime = 0f;

    public void Start()
    {
        HealthText.text = "Health: " + _playerHP;
        ItemText.text = "Coins: " + _itemsCollected;
        PointsText.text = "Points: " + _points;
        TimerText.text = FormatTime(_survivalTime);
        PointsFinalText.text = "" + _points;
        AmmoText.text = _ammo + " / 30";
    }

    void Update()
    {
        if (_playerHP > 0)
        {
            _survivalTime += Time.deltaTime;
            TimerText.text = FormatTime(_survivalTime);
        }
    }

    public void GameOver()
    {
        SurvivalTimeText.text = FormatTime(_survivalTime);
        PointsFinalText.text = "" + _points;

        Time.timeScale = 0;
        EndScreen.SetActive(true);
        hud.SetActive(false);

        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;
            ItemText.text = "Coins: " + _itemsCollected;
        }
    }

    public int Points
    {
        get { return _points; }
        set
        {
            _points = value;
            PointsText.text = "Points: " + _points;
        }
    }

    public int Health
    {
        get { return _playerHP; }
        set
        {
            if (_playerHP <= 0)
                return;
            _playerHP = Mathf.Max(0, value);
            HealthText.text = "Health: " + _playerHP;

            if (_playerHP <= 0)
                GameOver();
        }
    }

    public int Ammo
    {
        get { return _ammo; }
        set
        {
            _ammo = Mathf.Clamp(value, 0, 30);
            AmmoText.text = _ammo + " / 30"; ;
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        return $"{minutes:00}:{seconds:00}";

    }
}
