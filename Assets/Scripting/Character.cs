using UnityEngine;

public class Character : MonoBehaviour
{
    void Start()
    {
        CharacterData hero = new CharacterData();
        CharacterData heroine = new CharacterData("Aria");
        heroine.exp = 2000;
        Debug.LogFormat("Hero: {0},{1}", hero.name, hero.exp);
        Debug.LogFormat("Heroine: {0}", heroine.name, heroine.exp);
    } 

    public class CharacterData
{
        public string name;
        public int exp = 0;

            public CharacterData()
        {
            name = "Jiro";
            exp = 1500;
        }

        public CharacterData(string name)
        {
            this.name = name;
        }
    }
}
