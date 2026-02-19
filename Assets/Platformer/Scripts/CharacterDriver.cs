using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterDriver : MonoBehaviour
{
    // yeah man idk what went wrong this class: 
    // current bugs: clamping isn't working, character infinitely goes forward. jumping isn't working  
    
    
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float groundAcceleration = 15f;

    public float apexHeight = 4.5f;
    public float apexTime = 0.5f;  

    Vector2 _velocity; 
    CharacterController _controller; 
    // _ denotes that controller is not local to the file. 
    
    
    void Start()
    {
        // facingRight = Quaternion.identity;
        // facingLeft = Quaternion.Euler(0f, 180f, 0f); 
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {       
        float direction = 0f;
        if (Keyboard.current.dKey.isPressed) direction += 1f;
        // Debug.Log(direction);
        if (Keyboard.current.aKey.isPressed) direction -= 1f;
        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;
     
        float gravityModifier = 1f; 
        
        if (_controller.isGrounded)
        {
            if (direction != 0f) 
            { 
                if (Mathf.Sign(direction) != Mathf.Sign(_velocity.x))
                {
                    _velocity.x = 0f;
                }
                     
                _velocity.x += direction * groundAcceleration * Time.deltaTime;
                _velocity.x += Mathf.Clamp(_velocity.x, -walkSpeed, walkSpeed);

                // transform.rotation = (direction > 0f) ? facingRight : facingLeft; 
            }
            else
            {
                _velocity.x = Mathf.MoveTowards(_velocity.x, 0f, groundAcceleration * Time.deltaTime); 
            }

            if (jumpPressedThisFrame)
                _velocity.y = 2f * apexHeight / apexTime;
        }
        else
        {
            if (!jumpHeld)
            {
                gravityModifier = 2f;
            }
            else
            {
                _velocity.y = -1f;
            }
        }


        float gravity = 2f * apexHeight / (apexTime * apexTime); 
        _velocity.y -= gravity * gravityModifier * Time.deltaTime; 

        float deltaX = _velocity.x * Time.deltaTime;
        float deltaY = _velocity.y * Time.deltaTime; 
        
        Vector3 deltaPosition = new Vector3(deltaX, deltaY, 0f) * Time.deltaTime; 
        CollisionFlags collisions = _controller.Move(deltaPosition);

        if ((collisions & CollisionFlags.CollidedAbove) != 0)
        {
            _velocity.y = -1f; 
        }
        if ((collisions & CollisionFlags.CollidedSides) != 0)
        {
            _velocity.y = 0f; 
        }
        
        // Debug.Log($"Grounded: {_controller.isGrounded}");
    }
}
