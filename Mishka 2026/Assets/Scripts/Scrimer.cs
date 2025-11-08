using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scrimer : MonoBehaviour
{
    public AudioSource sound;
    public GameObject scrimer;
    private bool canMove = true;

    public BoxCollider collider;

    void Start()
    {
        
    }


    void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player") && canMove == true)
        {
            scrimer.gameObject.transform.Rotate(0, -40, 0);
            sound.Play();
            collider.isTrigger = false;
            canMove = false;
        }
    }
    
}
