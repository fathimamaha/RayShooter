using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour {
  public enum RotationAxes {                
    MouseXAndY = 0,
    MouseX = 1,
    MouseY = 2
  }

  public float sensitivityHor = 9.0f;  
  public float sensitivityVert = 9.0f;

  //this is not working
  private float minimumVert = -45.0f;    
  private float maximumVert = 45.0f;    

  private float rotationX = 0f;




  public RotationAxes axes;           

    void Update() {



        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 mouseDelta = mouse.delta.ReadValue();

        // 1. Accumulate and clamp vertical pitch
        rotationX -= mouseDelta.y * sensitivityVert * Time.deltaTime;
        rotationX = Mathf.Clamp(rotationX, minimumVert, maximumVert);

        // 2. Add horizontal yaw to current Y angle
        float rotationY = transform.localEulerAngles.y + mouseDelta.x * sensitivityHor * Time.deltaTime;

        // 3. Apply absolute rotation (Z = 0 prevents camera tilt/roll)
      

      //player starts with lookin gat z axis

        // Safety check in case no mouse is connected
        // if (Mouse.current == null) return;

        // 2. Read mouse movement using the new Input System
        // Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        
        // float mouseX = mouseDelta.x * Time.deltaTime;

        //mouse up is acrually negative? confirm this
        // float mouseY = -mouseDelta.y * Time.deltaTime;



        if (axes == RotationAxes.MouseX) { 
          //my floor is in its own cooridnatiin system & camera on its own is resting on the y axis
          //so to look around horizonatally stanfin on the y axis
          //i need to rotate on the y axis and i want it to be the horizonral x of my mouse
          transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, rotationY, 0f);

        }
        else if (axes == RotationAxes.MouseY) {
          transform.localEulerAngles = new Vector3(rotationX, transform.localEulerAngles.x, 0f);
        }
        else {
            // both horizontal and vertical rotation here      ❺
          transform.localEulerAngles = new Vector3(rotationX, rotationY, 0f);
        }
    }

}
