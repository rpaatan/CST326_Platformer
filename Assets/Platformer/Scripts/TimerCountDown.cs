using UnityEngine;
using TMPro; 

public class TimerCountDown : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    float timeLeft = 500;
    
    void Update()
    {
        timeLeft -= Time.deltaTime; 
        timeText.text = $"TIME\n{((int)timeLeft).ToString()}"; 
    }
}
