using TMPro;
using UnityEngine;

public class GameBehaviour : MonoBehaviour
{
    public TextMeshProUGUI HealthText, ItemText, ProgressText;

    public GameObject EndScreen;
    public GameObject hud;


    private int _itemsCollected = 0;
    private int _playerHP = 10;
    private string _ItemBasedText;
    private string _HealthBaseText;
    public int MaxItems = 4;

    public void Start()
    {
        _ItemBasedText = ItemText.text;
        UpdateText(ItemText, _ItemBasedText, _itemsCollected);
        _HealthBaseText = HealthText.text;
        UpdateText(HealthText, _HealthBaseText, _playerHP);
    }

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;
            ItemText.text = "Items Collected: " + Items;
            if (_itemsCollected >= MaxItems)
                ProgressText.text = "You've found all the items!";
            else
                ProgressText.text = "Item found, only " + (MaxItems - _itemsCollected) + "more to go!";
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
            UpdateText(HealthText, _HealthBaseText, _playerHP);

            if (_playerHP <= 0)
            {
                EndScreen.SetActive(true);
                hud.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
    void UpdateText(TextMeshProUGUI whichText, string baseText, int value)
    {
        whichText.text = baseText + value;
    }
}
 