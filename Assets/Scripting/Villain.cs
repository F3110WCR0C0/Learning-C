using UnityEngine;

public class Villain : MonoBehaviour
{
    public class VillainData
    {
        public Character.CharacterData character;
        public Weapon.WeaponData weapon;

        public VillainData(string name, string weaponName, int damage)
        {
            character = new Character.CharacterData(name);
            weapon = new Weapon.WeaponData(weaponName, damage);
        }

        public void PrintStatsInfo()
        {
            Debug.LogFormat("I {0} will cut you down with my {1} of pain",
                character.name, weapon.name);

            weapon.PrintWeaponStats();
        }
    }

    void Start()
    {
        VillainData villain1 = new VillainData("Mork", "Sword", 100);
        VillainData villain2 = new VillainData("Cruella", "Whip", 75);
        VillainData villain3 = new VillainData("Dellano", "Hanky", 50);

        villain1.PrintStatsInfo();
        villain2.PrintStatsInfo();
        villain3.PrintStatsInfo();
    }
}