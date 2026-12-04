using UnityEngine;
using TMPro;
public class Inventory : MonoBehaviour
{
     public int keys = 0;
     public TMP_Text keyText;

     public void AddKey()
     {
      keys += 1;
      GameData.keys = keys;
      keyText.text = "열쇠 " + keys;
     }
    void Start()
    {
        keys = GameData.keys;
        keyText.text = "열쇠 " + keys;
    }
}

