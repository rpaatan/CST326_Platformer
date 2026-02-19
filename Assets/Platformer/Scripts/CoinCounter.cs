using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    public static int Coins; 
    public TextMeshProUGUI coinCounterText; 
    
    void Start()
    {
        Coins = 0; 
    }

    // Update is called once per frame
    void Update()
    {
        coinCounterText.text = "X" + Coins.ToString("00"); 
    }
}
