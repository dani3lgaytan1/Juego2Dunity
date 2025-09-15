using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class finalBoss : MonoBehaviour
{
    public GameObject BulletPrefab;
    
    public float speed = 2.0f;
    public float moveRange = 5f; // Rango de movimiento de izquierda a derecha
    public float shootInterval = 2.0f; // Intervalo entre disparos
    public int bulletCount = 8; // N�mero de balas disparadas en c�rculo
    public juegoPausado gano;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;
    private int health = 9; // Vida del jefe
    private float lastShootTime;
    //private bool isFacingRight = true;
    private float startX;
    private bool Muerto;
    private bool movingRight = true;
    private float directionTimer = 0f;   // Temporizador para cambiar de direcci�n
    public float changeDirectionTime = 3f; // Tiempo en segundos antes de cambiar

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        startX = transform.position.x;
    }

    void Update()
    {
        Movimiento();
        animator.SetBool("deathFinalBoss", Muerto);
    }

    private void Movimiento()
    {
        directionTimer += Time.deltaTime;  // Aumentar temporizador

        if (directionTimer >= changeDirectionTime)
        {
            movingRight = !movingRight;  // Cambia de direcci�n
            directionTimer = 0f;  // Reinicia temporizador
        }

        // Aplicar movimiento
        movement = movingRight ? Vector2.right : Vector2.left;
        rb.linearVelocity = movement * speed;

        // Disparar en todas las direcciones cada cierto tiempo
        if (Time.time > lastShootTime + shootInterval)
        {
            ShootCircular();
            lastShootTime = Time.time;
        }
    }
    private void ShootCircular()
    {
        float angleStep = 360f / bulletCount;
        Vector2 spawnPosition = new Vector2(transform.position.x, transform.position.y - 0.5f); // Dispara desde abajo

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep;
            Vector2 bulletDirection = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            GameObject bullet = Instantiate(BulletPrefab, spawnPosition , Quaternion.identity);
            bullet.GetComponent<bulleCode>().SetDirection(bulletDirection);
        }
    }
    public void EliminarCuerpo()
    {
        Destroy(gameObject);
    }


    public void mostrarMenuFinal()
    {

        print("wiiin");
        gano.JuegoGanado();


    }


    public void Hit()
    {
        health -= 1;
        print("herido boss");
        if (health == 0)
        {
            Muerto = true;
        }
    }
}
