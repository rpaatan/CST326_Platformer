using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    public static int _coins; 
    public TextMeshProUGUI coinCounterText; 
    
    void Start()
    {
        _coins = 0; 
    }

    // Update is called once per frame
    void Update()
    {
        coinCounterText.text = "X" + _coins.ToString("00"); 
    }
}
