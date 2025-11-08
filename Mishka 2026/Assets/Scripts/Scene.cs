using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Scene : MonoBehaviour, IPointerDownHandler
{
    public string scene;
    public AudioSource sound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerDown (PointerEventData eventData) 
	{
        sound.Play();
		SceneManager.LoadScene(scene);
	}
}
