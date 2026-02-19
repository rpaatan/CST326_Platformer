using UnityEngine;
using UnityEngine.InputSystem;

public class BlockInteractions : MonoBehaviour
{
    public Camera rayCamera;
    public Transform debugSphere;
    

    // Update is called once per frame
    void Update()
    {
       Vector3 mousePosition = Mouse.current.position.value;
       Ray screenRay = rayCamera.ScreenPointToRay(mousePosition);

       bool intersects = Physics.Raycast(screenRay, out RaycastHit hitInfo);

       if (Physics.Raycast(screenRay, out RaycastHit screenHitInfo))
       {
           Debug.DrawLine(screenRay.origin, screenHitInfo.point, Color.green);

           if (Mouse.current.leftButton.wasPressedThisFrame)
           {
               // debugSphere.position = screenHitInfo.point;
               if (intersects && screenHitInfo.collider.CompareTag("Brick"))
               {
                   GameObject block = screenHitInfo.transform.gameObject;
                   Destroy(block); 
               } 
               if (intersects && screenHitInfo.collider.CompareTag("Coin Block"))
               {
                   CoinCounter.Coins++; 
                   Debug.Log(CoinCounter.Coins);
               } 
           }
       }

    }
}
