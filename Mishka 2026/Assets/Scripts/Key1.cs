using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key1 : MonoBehaviour
{
    public bool haveKey = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision other)
    {
         if(other.gameObject.CompareTag("Key1") && Input.GetKey(KeyCode.E))
     {
             haveKey = true;
             Destroy(other.gameObject);
     }
    }
}
