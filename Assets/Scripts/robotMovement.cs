using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class robotMovement : MonoBehaviour
{
    public Transform player;
    public GameObject BulletPrefab;
    private Vector2 movement;
    private int Health = 2;
    private float LastShoot;
    
    public float speed = 2.0f;
    private Rigidbody2D rb;
    private bool recibiendoDanio;
    private bool enMovimiento;
    public float detectionRadius = 5.0f;
    private Animator Animator;
    private bool Muerto;

    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
        

    }

    void Update()
    {

        Movimiento();
        Animator.SetBool("robotRun", enMovimiento);
        Animator.SetBool("robotDeath", Muerto);
    }


    private void Movimiento()
    {

        if (player == null) return;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < detectionRadius)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            if (direction.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            if (direction.x > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }

            movement = new Vector2(direction.x, 0);

            enMovimiento = true;
        }
        else
        {
            movement = Vector2.zero;
            enMovimiento = false;
        }

        // Si está lo suficientemente cerca, dispara
        if (distanceToPlayer < detectionRadius && Time.time > LastShoot + 0.60f && Muerto != true)
        {
            Shoot();
            LastShoot = Time.time;
        }

        if (!recibiendoDanio)
            rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
    }
    private void Shoot()
    {
        //print("shootttt alv");
       Vector3 direction = new Vector3(transform.localScale.x, 0.0f, 0.0f);
       GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.16f, Quaternion.identity);
       bullet.GetComponent<bulleCode>().SetDirection(direction);
    }


    public void EliminarCuerpo()
    {
        Destroy(gameObject);
    }

    public void Hit()
    {
        Health -= 1;
        if (Health == 0){
            Muerto = true;
            
            //print("se murio el robot");
           // print(Muerto);
            //Destroy(gameObject);
 
           
        }

    }
}
