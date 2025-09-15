
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulleCode : MonoBehaviour
{

    public float Speed;
    public AudioClip Sound;

    private Rigidbody2D Rigidbody2D;
    private Vector3 Direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Rigidbody2D = GetComponent<Rigidbody2D>();
        Camera.main.GetComponent<AudioSource>().PlayOneShot(Sound);

    }

    private void FixedUpdate()
    {
        Rigidbody2D.linearVelocity = Direction * Speed;
    }

    public void SetDirection(Vector3 direction)
    {
        Direction = direction;
    }

    public void DestroyBullet()
    { 
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        robotMovement robot = other.GetComponent<robotMovement>();
        MarkMovement mark = other.GetComponent<MarkMovement>();
        boss1Movement boss1 = other.GetComponent<boss1Movement>();
        finalBoss bossFinal = other.GetComponent<finalBoss>();
        if (robot != null)
        {
            robot.Hit();
            //print("robot");
        }
        if (mark != null)
        {
            mark.Hit();
           //print("mark");
        }
        if(boss1 != null)
        {
            boss1.Hit();
           // print("Booss1");
        }
        if (bossFinal != null)
        {
            bossFinal.Hit();
            //print("Booss1");
        }
        DestroyBullet();
    }


}
