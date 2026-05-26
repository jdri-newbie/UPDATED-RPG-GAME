using UnityEngine;

public class Enemy : MonoBehaviour
{   
    //public GameObject border;
    public int health;
    public float speed = 1f;
    float borderPosX;
    public Animator animator;
    public float attackInterval = 1f;
    float attackTimer = 0f;
    public float speedPerLevel = 0.2f;
    public int price = 1; // number of crystals given when destroyed
    public AudioClip deathSound;
    private AudioSource audioSource;
    


    private void Start()
    {
        speed += speedPerLevel * LevelController.level;
        borderPosX = Corn.singleton.transform.position.x;
        audioSource = GetComponent<AudioSource>();
    }

    void Update () 
    {
        float enemyPosX = transform.position.x;

        // Update timer
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }

        if (enemyPosX > borderPosX)
        {
            transform.position += -transform.right * speed * Time.deltaTime;
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);

            // Attack only when timer expires
            if (attackTimer <= 0)
            {
                Attack();
                attackTimer = attackInterval;
            }
        }
    }

    public void Attack()
    {
        Corn.singleton.TakeDamage();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    // New method: handle death and give crystals
    public void Die()
    {
        // Play death sound first
    audioSource.PlayOneShot(deathSound);

    // Give crystals
    Corn.singleton.AddCrystals(price);

    animator.SetBool("isMoving", false);

    enabled = false; // stops Update()

    GetComponent<Collider2D>().enabled = false;
    GetComponent<SpriteRenderer>().enabled = false;

    // Destroy after sound finishes
    Destroy(gameObject, deathSound.length);
    }

}