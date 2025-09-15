
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraScript : MonoBehaviour
{

    public Transform Mark;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Mark != null)
        {
            Vector3 position = transform.position;
            position.x = Mark.position.x;
            transform.position = position;
        }

    }
}
