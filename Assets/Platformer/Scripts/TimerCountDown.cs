using UnityEngine;
using TMPro; 

public class TimerCountDown : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public static bool _playerWon = false;
    public static bool _playerLost = false; 
    
    float timeLeft = 100;
    
    
    void Update()
    {
        if (_playerLost == false && _playerWon == false) 
            // if player hasn't won, or hasn't lost, then the timer will continue to decrease. 
        {
            updateTimer();
        } 
    }

    void updateTimer()
    {
        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timeText.text = $"TIME\n{((int)timeLeft).ToString()}";
        }
        
        if (timeLeft <= 0)
        {
            _playerLost = true; 
            Debug.Log("Player Lost. (Didn't reach the goal in time)");
            Time.timeScale = 0;
        }
    }
}
