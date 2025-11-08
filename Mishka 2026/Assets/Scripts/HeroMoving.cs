using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroMoving : MonoBehaviour
{
       Rigidbody rb;

    private float speed;

    private Vector3 direction;

    public float speedWalk = 3;


    
     private HeroFront frontObject;
  
        //public float extraGravity = 2;
    // Start is called before the first frame update
    void Start()
    {
        rb=GetComponent<Rigidbody>();

         frontObject = FindFirstObjectByType<HeroFront>();
        if(frontObject == null)
        {
            print("error Cant find the front object");
        }

     
       
    }

    // Update is called once per frame
    void Update()
    {

        if(frontObject.onTheLadder == false)
        {

        
        direction = new Vector3(0, 0, 0);

        

              rb.velocity = direction * speed + new Vector3(0,rb.velocity.y, 0);

            if(frontObject.onTheLadder == true)
                {
                    if(Input.GetKeyDown(KeyCode.Space))
                    {
                        frontObject.SetLadderStatus(false);
                    }
                }
        }
        if(frontObject.onTheLadder == true)
        {
            direction = new Vector3(0, 0, 0);

            if(Input.GetKey(KeyCode.W))
            {
                direction = Vector3.up;
            }

             if(Input.GetKey(KeyCode.S))
            {
                direction = Vector3.down;
            }

            rb.velocity = direction * speedWalk;
        }
        }
}
