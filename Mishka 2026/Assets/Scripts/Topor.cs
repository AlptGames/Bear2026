using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Topor : MonoBehaviour
{
    public BoxCollider collider;
    public Animator animator;
    public string[] triggers;
    private int index;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            index = Random.Range(0, triggers.Length);
            animator.SetTrigger(triggers[index]);
            collider.isTrigger = false;
            StartCoroutine(FuckingCoroutine());
           
        }
    }
    IEnumerator FuckingCoroutine()
    {
        yield return new WaitForSeconds(1f);
        animator.ResetTrigger(triggers[index]);
        collider.isTrigger = true;
    }
}
