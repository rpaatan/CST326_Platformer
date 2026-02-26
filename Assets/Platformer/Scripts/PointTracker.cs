using TMPro; 
using UnityEngine;

public class PointTracker : MonoBehaviour
{
    public static int _points; 
    public TextMeshProUGUI pointTrackerText; 
    
    
    void Start()
    {
        _points = 0; 
    }

    // Update is called once per frame
    void Update()
    {
        pointTrackerText.text = "MARIO\n" + _points.ToString("000000");
    }
}
