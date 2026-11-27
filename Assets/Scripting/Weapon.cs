using UnityEngine;

public class Weapon : MonoBehaviour
{

    public struct WeaponData
    {
        public string name;
        public int damage;

        public WeaponData(string name, int damage)
        {
            this.name = name;
            this.damage = damage;
        }

        public void PrintWeaponStats()
        {
            Debug.LogFormat("Weapon: {0} - {1} DMG", name, damage);
        }
    }
    void Start()
    {

        WeaponData sword = new WeaponData("Sword", 100);
        sword.PrintWeaponStats();
        
    }
}
