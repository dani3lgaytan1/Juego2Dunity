
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MarkMovement: MonoBehaviour

{


    public float Speed;
    public float JumpForce;
    public GameObject BulletPrefab;
    public juegoPausado pausa;

    public float longitudRaycast = 0.6f;  // Ajusta el valor según el tamaño del personaje


    private bool ensuelo;

    private Rigidbody2D Rigidbody2D;
    private Animator Animator;
    private float Horizontal;
    private bool Grounded;
    private float LastShoot; 
    public int Health = 15;
    public float alturaMortal = -10f;
    public LayerMask capaSuelo;
    private bool herido;
    private bool Muerto;


    private void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();


    }

    private void Update()
    {
        // Movimiento
        Horizontal = Input.GetAxisRaw("Horizontal");
       

        if (Horizontal < 0.0f) transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if (Horizontal > 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        Animator.SetBool("running", Horizontal != 0.0f);



        // Detectar Suelo
         Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);
        if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
        {
            Grounded = true;
            Animator.SetBool("jump", false);
            //print("piso");

        }
        else{
            Grounded = false;
           

        }
        // Salto
        if (Input.GetKeyDown(KeyCode.W) && Grounded)
        {
                Animator.SetBool("jump", true);
                Jump();
            //print("jump");
              
           
         }



        // Disparar
        if (Input.GetKey(KeyCode.Space) && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }

        // Comprobar si el personaje cayó fuera del escenario
        if (transform.position.y < alturaMortal)
        {
            print("cayo");
            Hit(); // Pierde una vida
            Respawn();

           
        }


        Animator.SetBool("hurt", herido);
        Animator.SetBool("death", Muerto);


    }

    private void Respawn()
    {
        // Reiniciar posición (ajusta según tu nivel)
        transform.position = new Vector3(0, 2, 0);
        Rigidbody2D.linearVelocity = Vector2.zero;
    }
    public void Hit()
    {
        if(!herido) {
       
        Health -= 1;
        herido = true;
        }

        if (Health == 0)
        {
            Muerto = true;
            

        }

    }

    public void DesactivaDanio()
    {
       herido = false;
     
    }

    public void EliminarCuerpo()
    {
        Destroy(gameObject);
    }

    public void mostrarMenuGameOver()
    {

        print("fame over");
        pausa.GameOver();
        

    }



    private void FixedUpdate()
    {
        Rigidbody2D.linearVelocity = new Vector2(Horizontal, Rigidbody2D.linearVelocity.y);
    }

    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce);
    }

    private void Shoot()
    {
        Vector3 direction;
        if (transform.localScale.x == 1.0f) direction = Vector3.right;
        else direction = Vector3.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.17f, Quaternion.identity);
        bullet.GetComponent<bulleCode>().SetDirection(direction);
    }

}
