using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class FPSInput : MonoBehaviour {


  public float speed = 6.0f; 

  private CharacterController charController;

  public float gravity = -9.8f;

  void Start() {
    //so collison control is taken care of witht he chafracters shape
    charController = GetComponent<CharacterController>();

  }

    void Update() {

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float moveX = 0f;
        float moveZ = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)  moveX -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveX += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)  moveZ -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)    moveZ += 1f;

        Vector3 movement = new Vector3(moveX, 0, moveZ);
        movement = Vector3.ClampMagnitude(movement, speed);

        //add gravity for y

        ///
        /// 
        /// 
        /// If the player object itself pitches up and down (X-axis), the entire player capsule tilts like an airplane taking off or diving. Because TransformDirection converts local directions using the player's full rotation:
/// Gravity (y = -9.8f in local space) tilts backward or forward instead of pulling straight down toward the floor.
//// Walking forward while looking up makes the player try to walk into the sky instead of across the ground.
        /// 
      
        /// 
        /// 2. How splitting MouseLook across two objects solves it
// By making the Camera a child of the Player in the Hierarchy, you separate the two axes of rotation:
// Player Object (MouseX only): Handles turning left and right. Because it never tilts up or down, the player capsule always stands straight up—so gravity always pulls straight down, and walking forward always moves along the floor.
// Camera Object (MouseY only): Handles nodding up and down. Because the camera is a child of the player, it automatically inherits the player's left/right rotation. When the player turns right, the camera turns right with it, while independently tilting up and down to look at the ceiling or floor.
        /// 


        movement.y = gravity;
        movement *= Time.deltaTime;
        movement = transform.TransformDirection(movement);
        charController.Move(movement);  
 

    }

}
