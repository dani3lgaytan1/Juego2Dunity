using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss1Movement : MonoBehaviour
{
    public Transform player;
    public GameObject BulletPrefab;
    public Transform shootPoint;  // Punto desde donde dispara
    public float speed = 2.0f;
    public float detectionRadius = 5.0f;
    public float followDuration = 3f;
    public float upwardDuration = 2f;
    public float shootInterval = 0.5f; // Tiempo entre disparos

    private Rigidbody2D rb;
    private Animator Animator;
    private Vector2 movement;
    private int Health = 6;
    private float lastShootTime;
    private float followTime = 0f;
    private bool movingUp = false;
    private bool recibiendoDanio = false;
    private bool enMovimiento = false;
    private bool Muerto; 
    private bool isFacingRight = true;

    public winGame win;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
    }

    void Update()
    {
        Movimiento();
        Animator.SetBool("deathBoss1", Muerto);
    }

    private void Movimiento()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (movingUp)
        {
            movement = Vector2.up;
            followTime += Time.deltaTime;
            if (followTime >= upwardDuration)
            {
                movingUp = false;
                followTime = 0f;
            }
        }
        else if (distanceToPlayer < detectionRadius)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            // Girar según la dirección
            if (direction.x < 0 && isFacingRight)
            {
                Flip();
            }
            else if (direction.x > 0 && !isFacingRight)
            {
                Flip();
            }

            movement = new Vector2(direction.x, 0);
            enMovimiento = true;

            followTime += Time.deltaTime;
            if (followTime >= followDuration)
            {
                movingUp = true;
                followTime = 0f;
            }
        }
        else
        {
            movement = Vector2.zero;
            enMovimiento = false;
        }

        // Disparar si está en rango
        if (distanceToPlayer < detectionRadius)
        {
            Shoot();
        }

        // Aplicar movimiento
        if (!recibiendoDanio)
            rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
    }

    private void Shoot()
    {
        if (Time.time > lastShootTime + shootInterval)
        {
            // Dirección hacia el jugador
            Vector3 direction = (player.position - transform.position).normalized;

            // Instanciación de la bala en la dirección calculada
            GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.45f, Quaternion.identity);
            bullet.GetComponent<bulleCode>().SetDirection(direction); // Usamos la dirección hacia el jugador

            // Actualizamos el tiempo del último disparo
            lastShootTime = Time.time;
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(isFacingRight ? 1 : -1, 1, 1);
    }

    public void Hit()
    {
        Health -= 1;
        if (Health == 0)
        {
            Muerto = true;
            print("boss1 death al");

           // Destroy(gameObject);
        }
    }

    public void EliminarCuerpo()
    {
        Destroy(gameObject);
    }



    public void mostrarMenuGameWin()
    {

        //print("GANOOO");
        win.JuegoGanado();


    }
}
