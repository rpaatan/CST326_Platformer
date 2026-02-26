using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            Debug.Log("Player hit avoidable object.");
        }

        if (other.gameObject.CompareTag("Goal") && TimerCountDown._playerLost != true && TimerCountDown._playerWon != true) { // if player has neither won, or lost, and collided with the goal, then set the player to won and announce it. 
            TimerCountDown._playerWon = true; 
            Debug.Log("Player has won!");
        }
        
        if (other.gameObject.CompareTag("Brick"))
        {
            // Debug.Log("player hit brick via trigger"); 
            PointTracker._points += 100;
            Destroy(other.transform.parent.gameObject);
        }
        
        if (other.gameObject.CompareTag("Coin Block"))
        {
            // Debug.Log("player hit coinblock via trigger"); 
            PointTracker._points += 100;
            CoinCounter._coins += 1; 
        }
    }
}

