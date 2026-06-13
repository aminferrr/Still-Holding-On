using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class YSort : MonoBehaviour
{
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // чем ниже объект — тем больше Order — тем он поверх
        sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * 10);
    }
}