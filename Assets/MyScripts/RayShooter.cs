using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class RayShooter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
        private Camera cam;
 
  void Start() {
    cam = GetComponent<Camera>();
  Cursor.lockState = CursorLockMode.Locked;   //lock the puse ucrosr to center       
  Cursor.visible = false;              //so that defauolt OS cursor is not shown               
}
 
void OnGUI() {
    int size = 50;
    
    // Create a custom style and set the font size
    GUIStyle style = new GUIStyle();
    style.fontSize = size;
    style.normal.textColor = Color.white; // Optional: sets color (defaults to black/invisible on dark backgrounds)
    style.alignment = TextAnchor.MiddleCenter; // Centers the text inside the box automatically

    // With MiddleCenter alignment, you just center the 50x50 box on the screen
    float posX = (cam.pixelWidth - size) / 2f;
    float posY = (cam.pixelHeight - size) / 2f;

    GUI.Label(new Rect(posX, posY, size, size), "*", style);
}


        void Update() {                                             
            //mouse left button
    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) {

      Vector3 point = new Vector3(cam.pixelWidth/2, cam.pixelHeight/2, 0);//ccamera is on the xy plane looking into z, so z vector 0
      Ray ray = cam.ScreenPointToRay(point);
      RaycastHit hit;

      if (Physics.Raycast(ray, out hit))
            {
                GameObject hitObject = hit.transform.gameObject;       //its always a game object , with some info          
                ReactiveTarget target = hitObject.GetComponent<ReactiveTarget>();
                if (target != null) {    
                  hitObject.GetComponent<WanderingAI>().SetAlive(false);                                     
                  target.ReactToHit();
                } else {
                  StartCoroutine(SphereIndicator(hit.point));
                }
                
            }
      }
  }
 
  private IEnumerator SphereIndicator(Vector3 pos) {          
    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere); ///programmatically cteate a game object
    sphere.transform.position = pos;
 
    yield return new WaitForSeconds(1);                       
 
    Destroy(sphere);                                          
  }
}
