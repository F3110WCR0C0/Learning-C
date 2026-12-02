//using System.Collections.Generic;
//using UnityEngine;

//public class Exereise12 : MonoBehaviour
//{
//    public int PlayerGold = 200;

//    public Dictionary<string, int> Prices = new Dictionary<string, int>()
//    {
//        {"Potion", 25 },
//        {"Sword", 120 },
//        {"Shield", 80 },
//        {"Map", 15 }
//    };

//    public void Start()
//    {
//        Debug.LogFormat("Items: {0}", Prices.Count);
//        Debug.Log(Prices["Sword"]);
//        BuyItem("Potion");
//        BuyItem("Honda Civic");
//        printDictionary();
//    }
       

//    public void BuyItem(string item)
//    {
//        if (!Prices.ContainsKey(item))
//        {
//            Debug.LogFormat("{0}, is not sold here.", item);
//        }

//        else if (PlayerGold >= Prices[item])
//        {
//            PlayerGold -= Prices[item];
//            Debug.LogFormat("Bought {0}. Gold left: {1}", item, PlayerGold);

//        }
//        else
//        {
//            Debug.LogFormat("Not enough gold for this item {0},", item);
//        }
//    }
//    public void printDictionary()
//    {
//        foreach (KeyValuePair<string, int> kvp in Prices)
//            Debug.LogFormat("KVP: ", kvp.Key, kvp.Value);
//    }
//}

