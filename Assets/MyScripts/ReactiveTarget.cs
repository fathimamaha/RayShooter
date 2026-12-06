using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ReactiveTarget : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ReactToHit()
    {
        StartCoroutine(Die());    
    }

    // Update is called once per frame
    private IEnumerator Die() //ienuinator is the return type for coroutines
    {
        this.transform.Rotate(-75, 0, 0);
    
    yield return new WaitForSeconds(1.5f);
    
    Destroy(this.gameObject);   
        
    }
}
