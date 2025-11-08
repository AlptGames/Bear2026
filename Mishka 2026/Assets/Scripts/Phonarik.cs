using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Phonarik : MonoBehaviour
{
    public AudioSource sound; // переменная для хранения звука включения фонарика

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F)) // если нажали на кнопку F (не обязательно именно F, можно любую другую)
        {
            GetComponent<Light>().enabled = !GetComponent<Light>().enabled; // сначала мы получаем компонент света в инспекторе, а потом просто включаем и выключаем этот компонент по нажатию кнопки
            sound.Play(); // воспроизводим звук
        }
    }
}
