using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door1 : MonoBehaviour
{
    public Key1 script; 
    public bool isOpened = false;
    public BoxCollider collider;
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
        script = other.gameObject.GetComponent<Key1>();
        if(script.haveKey == true)
        {
            isOpened = true;
            collider.isTrigger = true;
        }
        else
        {
            Debug.Log("no key");
        }
    }
}
